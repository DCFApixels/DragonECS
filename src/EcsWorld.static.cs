#if DISABLE_DEBUG
#undef DEBUG
#endif
using DCFApixels.DragonECS.Core;
using DCFApixels.DragonECS.Core.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace DCFApixels.DragonECS
{
    public partial class EcsWorld
    {
        #region Consts
        private const short NULL_WORLD_ID = 0;

        private const short GEN_STATUS_SEPARATOR = 0;
        private const short GEN_WAKEUP_MASK = 0x7fff;
        private const short GEN_SLEEP_MASK = ~GEN_WAKEUP_MASK;

        private const int DEL_ENT_BUFFER_SIZE_OFFSET = 5;
        private const int DEL_ENT_BUFFER_MIN_SIZE = 64;
        #endregion

        private static EcsWorld[] _worlds = Array.Empty<EcsWorld>();
        private static readonly IdDispenser _worldIdDispenser = new IdDispenser(4, 0, n => Array.Resize(ref _worlds, n));
        private static readonly object _worldLock = new object();
        private static readonly HashSet<EcsWorld> _worldsBeingReset = new HashSet<EcsWorld>();
        // Accessed under _worldLock; deliberately survives ResetStaticState.
        private static int _lastWorldInstanceID;

        private StructList<WorldComponentPoolAbstract> _worldComponentPools;
        private int _builtinWorldComponentsCount = 0;

        public static int AllWorldsCount
        {
            get { return _worldIdDispenser.Count - 1; }
        }
        public static ReadOnlySpan<int> AllWorldIDs
        {
            get { return _worldIdDispenser.Used.Slice(1, _worldIdDispenser.Count - 1); }
        }
        static EcsWorld()
        {
            _worlds[NULL_WORLD_ID] = new NullWorld();
        }

        /// <summary>
        /// Return the world table entry for the specified world ID without checking whether the world is alive.
        /// </summary>
        /// <param name="worldID">World identifier.</param>
        /// <returns>The registered world, or null for an unused or destroyed in-range world ID.</returns>
        /// <remarks>
        /// In DEBUG builds an out-of-range ID throws <see cref="ArgumentOutOfRangeException"/>; in stability mode it
        /// returns null. In unchecked builds the caller is responsible for supplying an in-range ID. Thread-safe.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static EcsWorld GetWorld(short worldID)
        {// ts
#if DEBUG
            if ((uint)worldID >= (uint)_worlds.Length) { Throw.ArgumentOutOfRange(); }
#elif DRAGONECS_STABILITY_MODE
            if ((uint)worldID >= (uint)_worlds.Length) { return null; }
#endif
            return _worlds[worldID];
        }
        /// <summary>
        /// Try to get an EcsWorld by id. Validates existence and that world is not destroyed.
        /// </summary>
        /// <param name="worldID">World identifier to lookup.</param>
        /// <param name="world">Out parameter receiving the world when found and valid.</param>
        /// <returns>True if a valid, non-destroyed world was found; otherwise false.</returns>
        /// <remarks>Thread-safe.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryGetWorld(short worldID, out EcsWorld world)
        {// ts
            if ((uint)worldID >= (uint)_worlds.Length)
            {
                world = null;
                return false;
            }
            world = _worlds[worldID];
            return world.IsNullOrDetroyed() == false && worldID != 0;
        }

        private void ReleaseData(short worldID)
        {// ts
            lock (_worldLock)
            {
                foreach (var controller in _worldComponentPools)
                {
                    controller.Release(worldID);
                }
                _worldComponentPools.Clear();
            }
        }
        /// <summary>
        /// Return a reference to a world-scoped data object of type T for the specified world id, creating it if necessary.
        /// </summary>
        /// <typeparam name="T">Type of world-scoped component or controller.</typeparam>
        /// <param name="worldID">World identifier.</param>
        /// <returns>Reference to the data instance for the specified world.</returns>
        /// <remarks>
        /// Registration and lookup are thread-safe; concurrent access to the returned value must be synchronized by the caller.
        /// Reacquire the reference after registering components of the same type in any world: storage growth may invalidate it.
        /// Lifecycle callback references remain valid until their protected callback scope ends, even during nested registration.
        /// The reference must not be used after this component is released or its world is destroyed.
        /// If a reference type implements <see cref="IEcsWorldComponent{T}"/>, a warning is printed once and its lifecycle
        /// callbacks are ignored. Lifecycle callbacks are supported only for value types.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref T GetData<T>(short worldID)
        {
            return ref WorldComponentPool<T>.GetForWorld(worldID);
        }

        /// <summary>Returns a read-only reference to world-scoped data, initializing it if necessary.</summary>
        /// <inheritdoc cref="GetData{T}(short)" path="/member/remarks"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref readonly T ReadData<T>(short worldID) => ref GetData<T>(worldID);

        /// <summary>
        /// Check whether a world-scoped data object of type T exists for the specified world id.
        /// </summary>
        /// <typeparam name="T">Type of world-scoped component or controller.</typeparam>
        /// <param name="worldID">World identifier.</param>
        /// <returns>True if the data instance exists for the world; otherwise false.</returns>
        /// <remarks>Thread-safe.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasData<T>(short worldID)
        {
            return WorldComponentPool<T>.Has(worldID);
        }
        /// <summary>
        /// Unchecked access to a world-scoped data object of type T for the specified world id.
        /// Use when caller guarantees existence.
        /// </summary>
        /// <typeparam name="T">Type of world-scoped component or controller.</typeparam>
        /// <param name="worldID">World identifier.</param>
        /// <returns>Reference to the data instance for the specified world (unchecked).</returns>
        /// <remarks>
        /// Lookup is thread-safe; concurrent access to the returned value must be synchronized by the caller.
        /// Reacquire the reference after registering components of the same type in any world.
        /// Do not use it after this component is released or its world is destroyed.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref T GetDataUnchecked<T>(short worldID)
        {
            return ref WorldComponentPool<T>.GetForWorldUnchecked(worldID);
        }

        /// <summary>Returns a read-only reference to existing world-scoped data without runtime checks.</summary>
        /// <inheritdoc cref="GetDataUnchecked{T}(short)" path="/member/remarks"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ref readonly T ReadDataUnchecked<T>(short worldID) => ref GetDataUnchecked<T>(worldID);

        /// <summary>
        /// Destroy registered worlds except those with <see cref="PreserveOnStaticReset"/> set to true.
        /// </summary>
        public static void ResetStaticState()
        {
            ResetStaticState(aggressive: false);
        }

        /// <summary>
        /// Destroy worlds, optionally ignoring their preservation flags and draining worlds created by callbacks.
        /// </summary>
        /// <param name="aggressive">If true, destroy protected worlds as well.</param>
        /// <remarks>
        /// Surviving worlds retain their IDs, entities, pools, queries and world components.
        /// NullWorld is never destroyed. Non-aggressive cleanup only processes worlds registered when it begins.
        /// Aggressive cleanup also destroys worlds created by callbacks; those callbacks must eventually stop creating worlds.
        /// When no real worlds remain, the registry and ID allocator are cleared. Instance IDs are never reset.
        /// Does not preserve objects across a runtime or Unity domain reload. Thread-safe for world registration;
        /// callers must synchronize ongoing work in worlds being destroyed.
        /// </remarks>
        public static void ResetStaticState(bool aggressive)
        {
            lock (_worldLock)
            {
                bool destroyedAny;
                do
                {
                    destroyedAny = false;
                    // Callbacks may create/destroy worlds or invoke another reset.
                    // Snapshot references so recycled IDs cannot retarget an entry in this pass.
                    var worlds = new EcsWorld[AllWorldsCount];
                    for (int i = 0; i < worlds.Length; i++)
                    {
                        worlds[i] = _worlds[_worldIdDispenser.Used[i + 1]];
                    }
                    for (int i = 0; i < worlds.Length; i++)
                    {
                        var world = worlds[i];
                        if (world == null || world.IsDestroyed) { continue; }
                        if (!aggressive && world.PreserveOnStaticReset) { continue; }
                        // Entity/component deletion callbacks run before IsDestroyed becomes true.
                        // A nested static reset must not recursively destroy the same world.
                        if (!_worldsBeingReset.Add(world)) { continue; }
                        try
                        {
                            world.Destroy();
                            destroyedAny = true;
                        }
                        finally { _worldsBeingReset.Remove(world); }
                    }
                }
                while (aggressive && destroyedAny && AllWorldsCount > 0);

                // Destroy releases individual IDs. Retain the allocator while any worlds survive,
                // otherwise a subsequent world could reuse the ID of a protected world.
                if (AllWorldsCount == 0)
                {
                    var nullworld = _worlds[NULL_WORLD_ID];
                    _worlds = new EcsWorld[_worldIdDispenser.Capacity];
                    _worlds[NULL_WORLD_ID] = nullworld;
                    _worldIdDispenser.ReleaseAll();
                }
            }
        }

        #region WorldComponentPool
        public ReadOnlySpan<WorldComponentPoolAbstract> GetWorldComponents()
        {
            return new ReadOnlySpan<WorldComponentPoolAbstract>(
                _worldComponentPools._items,
                _builtinWorldComponentsCount,
                _worldComponentPools._count - _builtinWorldComponentsCount);
            //return new ReadOnlySpan<WorldComponentPoolAbstract>(_worldComponentPools._items, 0, _builtinWorldComponentsCount);
        }
        /// <summary>
        /// Returns a read-only span of all registered world singleton component pools including builtins.
        /// </summary>
        /// <returns>All registered world-component pool controllers.</returns>
        public ReadOnlySpan<WorldComponentPoolAbstract> GetAllWorldComponents()
        {
            return _worldComponentPools.AsReadOnlySpan();
        }
        /// <summary>
        /// Abstract base describing a controller for a per-world singleton component pool.
        /// Implementations provide typed access and lifecycle hooks for world-specific data.
        /// </summary>
        public abstract class WorldComponentPoolAbstract
        {
            protected static readonly Type[] _builtinTypes = new Type[]
            {
                typeof(AspectCache<>),
                typeof(PoolCache<>),
                typeof(WhereQueryCache<,>),
                typeof(EcsMask.WorldMaskComponent),
            };
            internal readonly bool _isBuiltin;
            protected WorldComponentPoolAbstract()
            {
                Type type = ComponentType;
                if (type.IsGenericType) { type = type.GetGenericTypeDefinition(); }
                _isBuiltin = Array.IndexOf(_builtinTypes, type) >= 0;
            }
            /// <summary>
            /// The System.Type of the world component handled by this controller.
            /// </summary>
            public abstract Type ComponentType { get; }
            /// <summary>
            /// Invoke the implementation's presence check for the specified world id.
            /// </summary>
            /// <param name="worldID">World identifier to check.</param>
            public abstract void Has(short worldID);
            /// <summary>
            /// Release and destroy the component instance for the specified world id.
            /// </summary>
            /// <param name="worldID">World identifier whose component should be released.</param>
            public abstract void Release(short worldID);
            /// <summary>
            /// Get the raw (untyped) component instance for the specified world id.
            /// </summary>
            /// <param name="worldID">World identifier whose component should be returned.</param>
            /// <returns>The boxed component value.</returns>
            public abstract object GetRaw(short worldID);
            /// <summary>
            /// Set the raw (untyped) component instance for the specified world id.
            /// </summary>
            /// <param name="worldID">World identifier whose component should be set.</param>
            /// <param name="raw">Boxed component value.</param>
            public abstract void SetRaw(short worldID, object raw);
        }
        private static class WorldComponentPool<T>
        {
            private static T[] _items = new T[4];
            // During a ref callback, each larger array owns only the range beyond
            // its predecessor's capacity. Prefixes are copied at the outermost exit.
            private static List<T[]> _deferredItems;
            private static int _activeRefCallbacks;
            private static short[] _mapping = new short[4];
            private static short _count;
            private static short[] _recycledItems = new short[4];
            private static short _recycledItemsCount;
            private static bool _referenceTypeWarningPrinted;
            private static HashSet<short> _releasing;
            private static readonly IEcsWorldComponent<T> _interface = EcsWorldComponent<T>.CustomHandler;
            private static readonly Abstract _controller = new Abstract();

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ref T GetItem(int itemIndex)
            {// ts
                T[] items = _items;
                if ((uint)itemIndex < (uint)items.Length)
                {
                    return ref items[itemIndex];
                }
                return ref GetDeferredItem(itemIndex);
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            private static ref T GetDeferredItem(int itemIndex)
            {
                lock (_worldLock)
                {
                    // Another thread may have completed a collapse since GetItem
                    // read the smaller main array. Recheck while holding the lock.
                    T[] items = _items;
                    if ((uint)itemIndex < (uint)items.Length) { return ref items[itemIndex]; }
                    if (_deferredItems != null)
                    {
                        for (int i = 0; i < _deferredItems.Count; i++)
                        {
                            items = _deferredItems[i];
                            if ((uint)itemIndex < (uint)items.Length) { return ref items[itemIndex]; }
                        }
                    }
                    // Preserve the ordinary array bounds exception for an invalid index.
                    return ref _items[itemIndex];
                }
            }
            private static void EnsureItemCapacity(int itemIndex)
            {
                int deferredCount = _deferredItems == null ? 0 : _deferredItems.Count;
                int capacity = deferredCount == 0 ? _items.Length : _deferredItems[deferredCount - 1].Length;
                if (itemIndex < capacity) { return; }
                int newCapacity = ArrayUtility.CeilPow2Safe(itemIndex + 1);
                if (_activeRefCallbacks == 0)
                {
                    Array.Resize(ref _items, newCapacity);
                }
                else
                {
                    if (_deferredItems == null) { _deferredItems = new List<T[]>(4); }
                    _deferredItems.Add(new T[newCapacity]);
                }
            }
            private static void EndRefCallback()
            {
                if (--_activeRefCallbacks != 0 || _deferredItems == null || _deferredItems.Count == 0) { return; }
                T[] destination = _deferredItems[_deferredItems.Count - 1];
                Array.Copy(_items, 0, destination, 0, _items.Length);
                int start = _items.Length;
                for (int i = 0; i < _deferredItems.Count - 1; i++)
                {
                    T[] source = _deferredItems[i];
                    Array.Copy(source, start, destination, start, source.Length - start);
                    start = source.Length;
                }
                _items = destination;
                // Drop every obsolete array reference; retain only the small descriptor list.
                _deferredItems.Clear();
            }
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ref T GetForWorld(short worldID)
            {// зависит от GetItemIndex
                return ref GetItem(GetItemIndex(worldID));
            }
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ref T GetForWorldUnchecked(short worldID)
            {// ts
                short itemIndex;
                lock (_worldLock)
                {
                    if ((uint)worldID >= (uint)_mapping.Length) { Throw.ArgumentOutOfRange(); }
                    itemIndex = _mapping[worldID];
#if DEBUG
                    if (itemIndex <= 0) { Throw.ArgumentOutOfRange(); }
#endif
                }
                return ref GetItem(itemIndex);
            }
            public static int GetItemIndex(short worldID)
            {// ts
                lock (_worldLock)
                {
                    if ((uint)worldID >= (uint)_worlds.Length) { Throw.ArgumentOutOfRange(); }
                    if (_mapping.Length < _worlds.Length)
                    {
                        Array.Resize(ref _mapping, _worlds.Length);
                    }
                    short itemIndex = _mapping[worldID];
                    if (itemIndex == 0)
                    {
                        if (_worlds[worldID] == null || _worlds[worldID].IsDestroyed)
                        {
                            Throw.WorldComponentRegistrationAfterDestroy();
                        }
#if DEBUG
                        AllowedInWorldsAttribute.CheckAllows(_worlds[worldID], typeof(T));
#endif
                        if (typeof(T).IsValueType == false &&
                            _referenceTypeWarningPrinted == false &&
                            typeof(IEcsWorldComponent<T>).IsAssignableFrom(typeof(T)))
                        {
                            _referenceTypeWarningPrinted = true;
                            EcsDebug.PrintWarning(
                                $"Reference-type world component '{typeof(T)}' registered. " +
                                "IEcsWorldComponent<T> lifecycle callbacks are supported only for structs and will be ignored.");
                        }

                        itemIndex = _recycledItemsCount > 0 ? _recycledItems[_recycledItemsCount - 1] : (short)(_count + 1);
                        // Allocate before publishing the slot, so an allocation failure
                        // does not leave a half-registered component or consume a free slot.
                        EnsureItemCapacity(itemIndex);
                        if (_recycledItemsCount > 0) { _recycledItemsCount--; }
                        _count++;
                        _mapping[worldID] = itemIndex;

                        _activeRefCallbacks++;
                        try
                        {
                            _interface.Init(ref GetItem(itemIndex), _worlds[worldID]);
                        }
                        catch
                        {
                            Recycle(worldID, itemIndex);
                            throw;
                        }
                        finally
                        {
                            EndRefCallback();
                        }

                        var world = GetWorld(worldID);
                        // Explicit controller.Release does not remove the controller from
                        // the world's list; re-registration must not add it twice.
                        if (world._worldComponentPools.Contains(_controller) == false)
                        {
                            world._worldComponentPools.Add(_controller);
                            if (_controller._isBuiltin)
                            {
                                world._builtinWorldComponentsCount++;
                                world._worldComponentPools.SwapAt(
                                    world._worldComponentPools.Count - 1,
                                    world._builtinWorldComponentsCount - 1);
                            }
                        }
                    }
                    return itemIndex;
                }
            }
            private static void Release(short worldID)
            {// ts
                lock (_worldLock)
                {
                    if (_mapping.Length < _worlds.Length)
                    {
                        Array.Resize(ref _mapping, _worlds.Length);
                    }
                    short itemIndex = _mapping[worldID];
#if DEBUG && DRAGONECS_DEEP_DEBUG
                    if (itemIndex >= _worlds.Length)
                    {
                        Throw.DeepDebugException();
                    }
#endif
                    if (itemIndex != 0)
                    {
                        if (_releasing == null) { _releasing = new HashSet<short>(); }
                        if (_releasing.Add(worldID) == false) { return; }
                        _activeRefCallbacks++;
                        try
                        {
                            _interface.OnDestroy(ref GetItem(itemIndex), _worlds[worldID]);
                        }
                        finally
                        {
                            try { Recycle(worldID, itemIndex); }
                            finally
                            {
                                _releasing.Remove(worldID);
                                EndRefCallback();
                            }
                        }
                    }
                }
            }
            private static void Recycle(short worldID, short itemIndex)
            {
                if (_recycledItemsCount >= _recycledItems.Length)
                {
                    Array.Resize(ref _recycledItems, ArrayUtility.CeilPow2Safe(_recycledItemsCount + 1));
                }
                _recycledItems[_recycledItemsCount++] = itemIndex;
                GetItem(itemIndex) = default;
                _mapping[worldID] = 0;
                _count--;
            }
            public static bool Has(short worldID)
            {// ts
                lock (_worldLock)
                {
                    if ((uint)worldID >= (uint)_worlds.Length)
                    {
                        return false;
                    }
                    if (_mapping.Length < _worlds.Length)
                    {
                        Array.Resize(ref _mapping, _worlds.Length);
                    }
                    return _mapping[worldID] > 0;
                }
            }
            private sealed class Abstract : WorldComponentPoolAbstract
            {
                public sealed override Type ComponentType
                {
                    get { return typeof(T); }
                }
                public override void SetRaw(short worldID, object raw)
                {
                    WorldComponentPool<T>.GetForWorld(worldID) = (T)raw;
                }
                public sealed override void Has(short worldID)
                {
                    WorldComponentPool<T>.Has(worldID);
                }
                public sealed override object GetRaw(short worldID)
                {
                    return WorldComponentPool<T>.GetForWorld(worldID);
                }
                public sealed override void Release(short worldID)
                {
                    WorldComponentPool<T>.Release(worldID);
                }
            }
        }
        #endregion

        #region NullWorld
        [MetaTags(MetaTags.HIDDEN)]
        [MetaGroup(EcsConsts.PACK_GROUP, EcsConsts.OTHER_GROUP)]
        private sealed class NullWorld : EcsWorld
        {
            internal NullWorld() : base(new EcsWorldConfig(4, 4, 4, 4, 4), null, 0) { }
        }

        #endregion

        #region DebuggerProxy
        protected partial class DebuggerProxy
        {
            private short _worldID;
            public IEnumerable<object> WorldComponents
            {
                get
                {
                    _worldID = _world.ID;
                    return _world._worldComponentPools.ToEnumerable().Skip(_world._builtinWorldComponentsCount).Select(o => o.GetRaw(_worldID));
                }
            }
            public IEnumerable<object> AllWorldComponents
            {
                get
                {
                    _worldID = _world.ID;
                    return _world._worldComponentPools.ToEnumerable().Select(o => o.GetRaw(_worldID));
                }
            }
        }
        #endregion
    }
}
