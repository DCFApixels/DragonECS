<p align="center">
<img width="660" src="https://github.com/DCFApixels/DragonECS/assets/99481254/c09e385e-08c1-4c04-904a-36ad7e25e45b">
</p>

<p align="center">
<img alt="Version" src="https://img.shields.io/github/package-json/v/DCFApixels/DragonECS?color=%23ff4e85&style=for-the-badge">
<img alt="License" src="https://img.shields.io/github/license/DCFApixels/DragonECS?color=ff4e85&style=for-the-badge">
<a href="https://discord.gg/kqmJjExuCf"><img alt="Discord" src="https://img.shields.io/badge/Discord-JOIN-00b269?logo=discord&logoColor=%23ffffff&style=for-the-badge"></a>
<a href="http://qm.qq.com/cgi-bin/qm/qr?_wv=1027&k=IbDcH43vhfArb30luGMP1TMXB3GCHzxm&authKey=s%2FJfqvv46PswFq68irnGhkLrMR6y9tf%2FUn2mogYizSOGiS%2BmB%2B8Ar9I%2Fnr%2Bs4oS%2B&noverify=0&group_code=949562781"><img alt="QQ" src="https://img.shields.io/badge/QQ-JOIN-00b269?logo=tencentqq&logoColor=%23ffffff&style=for-the-badge"></a>
</p>

# DragonECS - C# Entity Component System Фреймворк

<table>
  <tr></tr>
  <tr>
    <td colspan="3">Readme Languages:</td>
  </tr>
  <tr></tr>
  <tr>
    <td nowrap width="100">
      <a href="README-RU.md">
        <img src="https://github.com/user-attachments/assets/3c699094-f8e6-471d-a7c1-6d2e9530e721"><br/>
        <span>Русский</span>
      </a>  
    </td>
    <td nowrap width="100">
      <a href="https://github.com/DCFApixels/DragonECS">
        <img src="https://github.com/user-attachments/assets/30528cb5-f38e-49f0-b23e-d001844ae930"><br/>
        <span>English</span>
      </a>  
    </td>
    <td nowrap width="100">
      <a href="README-ZH.md">
        <img src="https://github.com/user-attachments/assets/8e598a9a-826c-4a1f-b842-0c56301d2927"><br/>
        <span>中文</span>
      </a>  
    </td>
  </tr>
</table>

DragonECS - это [ECS](https://en.wikipedia.org/wiki/Entity_component_system) фреймворк, нацеленный на максимальную удобность, модульность, расширяемость и производительность динамического изменения сущностей. Разработан на чистом C#, без зависимостей и генерации кода. Вдохновлен [LeoEcs Lite](https://github.com/Leopotam/ecslite).

> [!Note]
> Есть вопросы или хотите быть в курсе разработки? Присоединяйтесь к нашему комьюнити! -> [Обратная связь](#обратная-связь)

## Оглавление
- [Установка](#установка)
- [Расширения](#расширения)
- [Быстрый старт](#быстрый-старт)
- [Основные концепции](#основные-концепции)
  - [Entity](#entity)
  - [Component](#component)
  - [System](#system)
- [Концепции фреймворка](#концепции-фреймворка)
  - [Пайплайн](#пайплайн)
    - [Построение](#построение)
    - [Внедрение зависимостей](#внедрение-зависимостей)
    - [Модули](#модули)
    - [Сортировка](#сортировка)
  - [Процессы](#процессы)
  - [Мир](#мир)
  - [Пул](#пул)
  - [Маска](#маска)
  - [Аспект](#аспект)
  - [Запросы](#запросы)
  - [Коллекции](#Коллекции)
  - [Корень ECS](#корень-ecs)
- [Многопоточность](#многопоточность)
- [Debug](#debug)
  - [Мета-Атрибуты](#мета-атрибуты)
  - [EcsDebug](#ecsdebug)
  - [Профилирование](#профилирование)
- [Define Symbols](#define-symbols)
- [Расширение фреймворка](#расширение-фреймворка)
  - [Компоненты мира](#компоненты-мира)
  - [Конфиги](#конфиги)
- [Проекты на DragonECS](#проекты-на-dragonecs)
- [FAQ](#faq)
- [Обратная связь](#обратная-связь)
- [Лицензия](#лицензия)


# Установка
Семантика версионирования - [Открыть](https://gist.github.com/DCFApixels/af79284955bf40e9476cdcac79d7b098#file-dcfapixels_versioning-md)
## Окружение
Обязательные требования:
+ Минимальная версия C#: 7.3.

Поддерживает:
+ NativeAOT;
+ Игровые движки с C#: Unity, Godot, MonoGame и т.д.

Протестировано на:
* **Unity:** Минимальная версия 2021.2.0.

## Установка для Unity
> Рекомендуется так же установить расширение [Интеграция с движком Unity](https://github.com/DCFApixels/DragonECS-Unity)
* ### Unity-модуль
Поддерживается установка в виде Unity-модуля при помощи добавления git-URL [в PackageManager](https://docs.unity3d.com/2023.2/Documentation/Manual/upm-ui-giturl.html): 
```
https://github.com/DCFApixels/DragonECS.git
```
Или ручного добавления этой строчки в `Packages/manifest.json`:
```
"com.dcfa_pixels.dragonecs": "https://github.com/DCFApixels/DragonECS.git",
```

* ### В виде исходников
Можно так же напрямую скопировать исходники фреймворка в проект.
    


# Расширения
* Интеграции:
    * [Unity](https://github.com/DCFApixels/DragonECS-Unity)
    * [Godot](https://gitlab.com/InauniusOwn/Libraries/DraGodot)
* Пакеты:
    * [Автоматическое внедрение зависимостей](https://github.com/DCFApixels/DragonECS-AutoInjections)
    * [Классическая C# многопоточность](https://github.com/DCFApixels/DragonECS-ClassicThreads)
    * [Recursivity](https://github.com/DCFApixels/DragonECS-Recursivity)
    * [Hybrid](https://github.com/DCFApixels/DragonECS-Hybrid)
    * [Графы](https://github.com/DCFApixels/DragonECS-Graphs)
* Утилиты:
    * [Упрощенный синтаксис](https://gist.github.com/DCFApixels/d7bfbfb8cb70d141deff00be24f28ff0)
    * [EcsRefPool](https://gist.github.com/DCFApixels/73e392ccabdd98b3d4a517017d8a3f22)
    * [Таймеры](https://gist.github.com/DCFApixels/71a416275660c465ece76242290400df)
    * [Однокадровые компоненты](https://gist.github.com/DCFApixels/46d512dbcf96c115b94c3af502461f60)
    * [Шаблоны кода IDE](https://gist.github.com/ctzcs/0ba948b0e53aa41fe1c87796a401660b) и [для Unity](https://gist.github.com/ctzcs/d4c7730cf6cd984fe6f9e0e3f108a0f1)
> *Твое расширение? Если разрабатываешь расширение для DragonECS, пиши [сюда](#обратная-связь).


# Быстрый старт
Эти два скрипта собирают базовый рабочий цикл DragonECS: создание мира, построение пайплайна, внедрение зависимостей, запуск систем, запрос сущностей через аспект, изменение компонентов через пулы и освобождение ресурсов.

**EcsRoot.cs**
```c#
using DCFApixels.DragonECS;
using UnityEngine;

public sealed class EcsRoot : MonoBehaviour
{
    private EcsWorld _world;
    private EcsPipeline _pipeline;

    private void Start()
    {
        // Мир хранит сущности и компоненты.
        _world = new EcsWorld();

        // Пайплайн хранит системы и управляет их жизненным циклом.
        _pipeline = EcsPipeline.New()
            // Внедряет зависимости в системы с IEcsInject<T>.
            .Inject(_world)
            // Добавляет системы проекта в нужном порядке.
            .Add(new MovementSystem())
            // Строит пайплайн и вызывает IEcsPreInit/IEcsInit.
            .BuildAndInit();
    }

    private void Update()
    {
        // Вызывает IEcsRun.Run() у всех run-систем.
        _pipeline.Run();
    }

    private void OnDestroy()
    {
        // Вызывает IEcsDestroy.Destroy() и освобождает ресурсы фреймворка.
        _pipeline.Destroy();
        _world.Destroy();
    }
}
```

**MovementSystem.cs**
```c#
using DCFApixels.DragonECS;

public struct Pose : IEcsComponent
{
    public float X;
    public float Y;
}

public struct Velocity : IEcsComponent
{
    public float X;
    public float Y;
}

public struct FreezedTag : IEcsTagComponent { }

public sealed class MovementSystem : IEcsRun, IEcsInject<EcsWorld>
{
    private EcsWorld _world;

    private class Aspect : EcsAspect
    {
        // Inc: сущность должна иметь компонент, а пул кешируется.
        public EcsPool<Pose> Poses = Inc;
        public EcsPool<Velocity> Velocities = Inc;

        // Exc: сущность не должна иметь компонент.
        public EcsTagPool<FreezedTag> FreezedTags = Exc;
    }

    public void Inject(EcsWorld world)
    {
        _world = world;
    }

    public void Run()
    {
        // Where возвращает все сущности, подходящие под маску аспекта.
        foreach (int e in _world.Where(out Aspect a))
        {
            ref Pose pose = ref a.Poses.Get(e);
            ref readonly Velocity velocity = ref a.Velocities.Read(e);

            pose.X += velocity.X;
            pose.Y += velocity.Y;
        }
    }
}
```


# Основные концепции
## Entity
**Сущности** - это то, к чему крепятся данные. Для доступа к сущности используются идентификаторы двух типов:
* `int` - однократный идентификатор, применяется в пределах одного тика. Не рекомендуется использовать для хранения;
* `entlong` - долговременный идентификатор с меткой поколения сущности. Подходит для хранения.
```c#
// Создание новой сущности в мире.
int entityID = _world.NewEntity();

// Удаление сущности.
_world.DelEntity(entityID);

// Копирование компонентов одной сущности в другую.
_world.CopyEntity(entityID, otherEntityID);

// Клонирование сущности.
int newEntityID = _world.CloneEntity(entityID);
```

<details>
<summary>Работа с entlong</summary>
 

```c#
// Конвертация int в entlong.
entlong entity = _world.GetEntityLong(entityID);
// упрощенная версия
entlong entity = (_world, entityID);

// Проверка что сущность еще жива.
if (entity.IsAlive) { }

// Конвертация entlong в int. Если сущность уже не существует, будет брошено исключение. 
int entityID = entity.ID;
// или
var (entityID, world) = entity;
 
// Конвертация entlong в int. Вернет true и ее int идентификатор, если сущность еще жива.
if (entity.TryGetID(out int entityID)) { }
```
 
 </details>

> 
 
> Сущности не могут существовать без компонентов, пустые сущности будут автоматически удаляться сразу после удаления последнего компонента либо в конце тика.

> `entlong` действует в пределах жизни исходного мира: повторное использование ID мира может оживить старый handle. При необходимости храните `EcsWorld.InstanceID` рядом с handle и сравнивайте его перед распаковкой в целевом мире.

## Component
**Компоненты** - это данные которые крепятся к сущностям.
```c#
// Компоненты IEcsComponent хранятся в обычном хранилище.
struct Health : IEcsComponent
{
    public float health;
    public int armor;
}
// Компоненты с IEcsTagComponent хранятся в оптимизированном для тегов хранилище.
struct PlayerTag : IEcsTagComponent {}
```

## System
**Системы** - это основная логика, тут задается поведение сущностей. Существуют в виде пользовательских классов, реализующих как минимум один из интерфейсов процессов. Основные процессы:
```c#
class SomeSystem : IEcsPreInit, IEcsInit, IEcsRun, IEcsDestroy
{
    // Будет вызван один раз в момент работы EcsPipeline.Init() и до срабатывания IEcsInit.Init().
    public void PreInit () { }
    
    // Будет вызван один раз в момент работы EcsPipeline.Init() и после срабатывания IEcsPreInit.PreInit().
    public void Init ()  { }
    
    // Будет вызван один раз в момент работы EcsPipeline.Run().
    public void Run () { }
    
    // Будет вызван один раз в момент работы EcsPipeline.Destroy().
    public void Destroy () { }
}
```
> Для реализации дополнительных процессов перейдите к разделу [Процессы](#Процессы).

<details>
<summary>Пример системы</summary>
 

```c#
// Система
class DamageSystem : IEcsRun, IEcsInject<EcsDefaultWorld>
{
    // Аспекты описаны в соответствующей главе
    class Aspect : EcsAspect
    {
        public EcsPool<DamageRequest> DamageRequests = Inc;
        public EcsPool<Health> Healths = Inc;
    }
    // Мир - хранилище сущностей, так же описан в соответствующей главе
    EcsDefaultWorld world;
    // Процесс Run
    public void Run()
    {
        // Итерируемся по сущностям, в рамках Run можно использовать int идентификаторы сущностей
        foreach (int e in world.Where(out Aspect a))
        {
            // Логика нанесения урона
            a.Healths[e].Points -= a.DamageRequests[e].Points;
        }
    }
    // Процесс Inject. Получение инстанса EcsDefaultWorld
    void IEcsInject<EcsDefaultWorld>.Inject(EcsDefaultWorld obj) => world = obj;
}
// Компоненты
public struct DamageRequest : IEcsComponent
{
    public float Points;
}
public struct Health : IEcsComponent
{
    public float Points;
}
```
 
 </details>



# Концепции фреймворка
## Пайплайн
Контейнер и движок систем. Отвечает за настройку очереди вызова систем, предоставляет механизм для сообщений между системами и механизм внедрения зависимостей. Реализован в виде класса `EcsPipeline`.
### Построение
За построение пайплайна отвечает Builder. В Builder добавляются системы, а в конце строится пайплайн. Пример:
```c#
EcsPipeline pipeline = EcsPipeline.New() // Создает Builder пайплайна.
    // Добавляет систему System1 в очередь систем.
    .Add(new System1())
    // Добавляет System2 в очередь после System1.
    .Add(new System2())
    // Добавляет System3 в очередь после System2, но в единичном экземпляре.
    .AddUnique(new System3())
    // Завершает построение пайплайна и возвращает его экземпляр.
    .Build(); 
pipeline.Init(); // Инициализация пайплайна.
```

```c#
class SomeSystem : IEcsRun, IEcsPipelineMember
{
    // Получить экземпляр пайплайна к которому принадлежит система.
    public EcsPipeline Pipeline { get ; set; }

    public void Run () { }
}
```
> Для одновременного построения и инициализации есть метод Builder.BuildAndInit();
### Внедрение зависимостей
Фреймворк реализует внедрение зависимостей для систем. Это процесс, который запускается вместе с инициализацией пайплайна и внедряет данные, переданные в Builder.

```c#
class SomeDataA { /* ... */ }
class SomeDataB : SomeDataA { /* ... */ }

// ...
SomeDataB _someDataB = new SomeDataB();
EcsPipeline pipeline = EcsPipeline.New()
    // ...
    // Внедрит _someDataB в системы реализующие IEcsInject<SomeDataB>.
    .Inject(_someDataB) 
    // Добавит системы реализующие IEcsInject<SomeDataA> в дерево инъекции,
    // теперь эти системы так же получат _someDataB.
    .Injector.AddNode<SomeDataA>()
    // ...
    .Add(new SomeSystem())
    // ...
    .BuildAndInit();

// ...
// Для внедрения используется интерфейс IEcsInject<T> и его метод Inject(T obj)
class SomeSystem : IEcsInject<SomeDataA>, IEcsRun
{
    SomeDataA _someDataA
    // obj будет экземпляром типа SomeDataB.
    public void Inject(SomeDataA obj) => _someDataA = obj;

    public void Run () 
    {
        _someDataA.DoSomething();
    }
}
```
> Использование встроенного внедрения зависимостей опционально. 

> Имеется [Расширение](#расширения) упрощающее синтаксис инъекций - [Автоматическое внедрение зависимостей](https://github.com/DCFApixels/DragonECS-AutoInjections).

### Модули
Группы систем реализующие общую фичу можно объединять в модули, и просто добавлять модули в Pipeline.
```c#
using DCFApixels.DragonECS;
class Module1 : IEcsModule 
{
    public void Import(EcsPipeline.Builder b) 
    {
        b.Add(new System1());
        b.Add(new System2());
        b.AddModule(new Module2());
        // ...
    }
}
```
```c#
EcsPipeline pipeline = EcsPipeline.New()
    // ...
    .AddModule(new Module1())
    // ...
    .BuildAndInit();
```

### Сортировка
Для управления расположением систем в пайплайне, вне зависимости от порядка добавления, есть 2 способа: Слои и Порядок сортировки.
#### Слои
Слой определяет место в пайплайне для вставки систем. Например, если необходимо чтобы система была вставлена в конце пайплайна, эту систему можно добавить в слой `EcsConsts.END_LAYER`.
```c#
const string SOME_LAYER = nameof(SOME_LAYER);
const string SOME_LAYER_2 = nameof(SOME_LAYER_2);
EcsPipeline pipeline = EcsPipeline.New()
    // ...
    // Вставляет новый слой перед конечным слоем EcsConsts.END_LAYER
    .Layers.Add(SOME_LAYER).Before(EcsConsts.END_LAYER)
    // Вставляет SOME_LAYER_2 слой в позицию после EcsConsts.BASIC_LAYER
    .Layers.Add(SOME_LAYER).After(EcsConsts.BASIC_LAYER)
    // Система SomeSystem будет вставлена в слой SOME_LAYER
    .Add(New SomeSystem(), SOME_LAYER) 
    // ...
    .BuildAndInit();
```
Встроенные слои расположены в следующем порядке:
* `EcsConsts.PRE_BEGIN_LAYER`
* `EcsConsts.BEGIN_LAYER`
* `EcsConsts.BASIC_LAYER` (По умолчанию системы добавляются сюда)
* `EcsConsts.END_LAYER`
* `EcsConsts.POST_END_LAYER`
#### Порядок сортировки
Для сортировки систем в рамках слоя используется int значение порядка сортировки. По умолчанию системы добавляются с `sortOrder = 0`.
```c#
EcsPipeline pipeline = EcsPipeline.New()
    // ...
    // Система SomeSystem будет вставлена в слой EcsConsts.BEGIN_LAYER 
    // и расположена после систем с sortOrder меньше 10.
    .Add(New SomeSystem(), EcsConsts.BEGIN_LAYER, 10)
    // ...
    .BuildAndInit();
```

## Процессы
Процессы - это очереди систем реализующие общий интерфейс, например `IEcsRun`. Для запуска процессов используются Runner-ы. Встроенные процессы запускаются автоматически. Есть возможность реализации пользовательских процессов.

<details>
<summary>Встроенные процессы</summary>
 
* `IEcsPreInit`, `IEcsInit`, `IEcsRun`, `IEcsDestroy` - процессы жизненного цикла `EcsPipeline`.
* `IEcsInject<T>` - Процессы системы [внедрения зависимостей](#Внедрение-зависимостей).
* `IOnInitInjectionComplete` - Так же процесс системы [внедрения зависимостей](#Внедрение-зависимостей), но сигнализирует о завершении инициализирующей инъекции.

</details>
 
<details>
<summary>Пользовательские процессы</summary>
 
Для добавления нового процесса создайте интерфейс наследованный от `IEcsProcess` и создайте раннер для него. Раннер это класс реализующий интерфейс запускаемого процесса и наследуемый от `EcsRunner<TInterface>`. Пример:
```c#
// Интерфейс процесса.
interface IDoSomethingProcess : IEcsProcess
{
    void Do();
}
```
``` c#
// Реализация раннера. Пример реализации можно так же посмотреть в встроенном процессе IEcsRun 
sealed class DoSomethingProcessRunner : EcsRunner<IDoSomethingProcess>, IDoSomethingProcess
{
    public void Do() 
    {
        foreach (var item in Process) item.Do();
    }
}
```
``` c#
// Добавление раннера при создании пайплайна.
_pipeline = EcsPipeline.New()
    // ...
    .AddRunner<DoSomethingProcessRunner>()
    // ...
    .BuildAndInit();

// Запуск раннера если раннер был добавлен.
_pipeline.GetRunner<IDoSomethingProcess>().Do();

// Или если раннер не был добавлен (вызов GetRunnerInstance также добавит раннер в пайплайн).
_pipeline.GetRunnerInstance<DoSomethingProcessRunner>().Do();
```

<details>
<summary>Расширенная реализация раннера</summary>

``` c#
internal sealed class DoSomethingProcessRunner : EcsRunner<IDoSomethingProcess>, IDoSomethingProcess
{
    // RunHelper упрощает реализацию по подобию реализации встроенных процессов. 
    // Автоматически вызывает маркер профайлера, а так же содержит try catch блок.
    private RunHelper _helper;
    protected override void OnSetup()
    {
        // Вторым аргументом задается имя маркера, если не указать, то имя будет выбрано автоматически.
        _helper = new RunHelper(this, nameof(Do));
    }
    public void Do()
    {
        _helper.Run(p => p.Do());
    }
}
```

</details>

> Требования реализации раннеров: 
> * Наследоваться от `EcsRunner<T>` можно только напрямую;
> * Раннер может содержать только один интерфейс(за исключением `IEcsProcess`);
> * Наследуемый класс `EcsRunner<T>`, должен так же реализовать интерфейс `T`;
    
> Не рекомендуется в цикле вызывать `GetRunner`, иначе кешируйте полученный раннер.

</details>

## Мир
Контейнер для сущностей и компонентов.
``` c#
// Создание экземпляра мира.
_world = new EcsDefaultWorld();

// Создание и удаление сущности по примеру из раздела Сущности.
var e = _world.NewEntity();
_world.DelEntity(e);

// Уничтожение мира и освобождение ресурсов. Обязательно вызывать, иначе он будет висеть в памяти.
_world.Destroy();
```
> Миры изолированы друг от друга и могут обрабатываться в отдельных потоках. Но мультипоточная обработка одного мира поддерживается только при отсутствии добавления/удаления компонентов у сущностей.

<details>
<summary>Очистка статики миров</summary>

`EcsWorld.ResetStaticState()` уничтожает зарегистрированные миры, кроме тех, у которых свойство `PreserveOnStaticReset` равно `true`:

``` c#
var testWorld = new EcsWorld();
testWorld.PreserveOnStaticReset = true;

EcsWorld.ResetStaticState(aggressive: false); // Сохраняет testWorld и его данные.
EcsWorld.ResetStaticState(aggressive: true);  // Игнорирует PreserveOnStaticReset.
```

Вызов без аргументов равнозначен `aggressive: false`. Свойство действует только на очистку статики: по завершении работы уничтожьте сохранённый мир через `testWorld.Destroy()`.

Unity автоматически использует неагрессивную очистку при смене Play Mode; для сохранения мира отключите **Reload Domain** в Enter Play Mode Settings. Это удобно для одновременного прогона тестов и работы в Play Mode. Свойство не сохраняет мир при перезагрузке сборок или домена.

</details>

### Конфигурация мира

Для инициализации мира сразу необходимого размера и сокращения времени прогрева, в конструктор можно передать экземпляр `EcsWorldConfig`.

``` c#
EcsWorldConfig config = new EcsWorldConfig(
    // Предварительно инициализирует вместимость мира для 2000 сущностей.
    entitiesCapacity: 2000, 
    // Предварительно инициализирует вместимость пулов для 2000 компонентов.
    poolComponentsCapacity: 2000
    // ... Есть и другие параметры
    );  
_world = new EcsDefaultWorld(config);
```

## Пул
Хранилище для компонентов. Предоставляет методы для добавления, чтения, изменения и удаления компонентов на сущностях. Пулы могут иметь разную реализацию для разных случаев применения. Так же поддерживается пользовательская реализация пулов. 

Существует три встроенных типа пулов:
* `EcsPool` -  Основной и универсальный пул. Хранит struct-компоненты реализующие `IEcsComponent`;
* `EcsTagPool` - Оптимизированный для компонентов-тегов. Хранит struct-компоненты реализующие `IEcsTagComponent`;
* `EcsValuePool` - Предназначен для unmanaged-компонентов и имеет Native-представление для поддержки Unity Jobs. Хранит unmanaged-компоненты реализующие `IEcsValueComponent`;

Пулы имеют 5 основных метода и их разновидности:
``` c#
// Один из способов получить пул из мира.
EcsPool<Pose> poses = _world.GetPool<Pose>();
 
// Добавляет компонент на сущность. Повторное добавление того же компонента вызовет ошибку. Используйте TryAddOrGet при неопределённости.
ref var addedPose = ref poses.Add(entityID);
 
// Возвращает компонент. Попытка получить компонент у сущности, у которой его нет, вызовет ошибку.
ref var gettedPose = ref poses.Get(entityID);
 
// Возвращает компонент только для чтения. Попытка получить компонент у сущности, у которой его нет, вызовет ошибку.
ref readonly var readonlyPose = ref poses.Read(entityID);
 
// Возвращает true, если у сущности есть компонент, иначе false.
if (poses.Has(entityID)) { /* ... */ }
 
// Удаляет компонент с сущности. Попытка удалить компонент, которого нет, вызовет ошибку.
poses.Del(entityID);
```

> [!WARNING]
> В Release сборках проверки корректности вызовов (`Add`/`Get`/`Del`) отключены для повышения производительности.

> Используйте `Try`-методы – они проверяют наличие компонента и при не корректном вызове не приводят к ошибкам.

> Define `DRAGONECS_STABILITY_MODE`, включает проверки в Release с безопасной обработкой вместо исключений. Подробнее в [Define Symbols](#define-symbols).

> Структурные изменения того же пула из `OnAdd`/`OnDel` компонента или любого из участвующих пулов из пользовательского `Copy` не поддерживаются: ссылки на компоненты могут стать неактуальными. Накапливайте изменения и выполняйте их после выхода из callback. В DEBUG выводится предупреждение один раз на пул; операция не блокируется и не становится безопасной, в том числе в Stability Mode.

<details>
<summary>Пользовательские пулы</summary>

Пулом выступает любой тип реализующий интерфейс `IEcsPoolImplementation<T>` и имеющий конструктор без параметров.

Ключевые моменты при реализации пула:
* За примером реализации пула можно обратиться к реализации встроенного пула `EcsPool<T>`.
* Интерфейс `IEcsPoolImplementation` и его члены не предназначены для публичного использования, члены интерфейса рекомендуется реализовывать явно.
* Подставленный в интерфейсе `IEcsPoolImplementation<T>` тип `T` и тип возвращаемый в свойствах `ComponentType` с `ComponentTypeID` должны совпадать.
* Обязательно регистрировать все изменения пула в экземпляре `EcsWorld.PoolsMediator` передаваемом в методе `OnInit`.
* `EcsWorld.PoolsMediator` предназначен только для использования внутри пула.
* Дефайн `DISABLE_POOLS_EVENTS` отключает реализуемые методы `AddListener` и `RemoveListener`.
* В статическом классе `EcsPoolThrowHelper` определены бросания наиболее распространенных видов исключений.
* В методе `OnReleaseDelEntityBuffer` происходит очистка удаленных сущностей.
* Рекомендуется определить интерфейс которым обозначаются компоненты для нового пула. На основе этого интерфейса можно реализовать методы расширения вроде `GetPool<T>()` для упрощенного доступа к пулам.
* Пулы должны реализовывать блокировку. Блокировка пула работает только в `Debug` режиме, и должна бросать исключения при попытке добавления или удаления компонента.

</details>

## Маска
Набор требований к компонентам сущности: какие компоненты должны присутствовать, а какие отсутствовать. Маска — это просто данные, она не выполняет поиск, а используется запросами для фильтрации сущностей.

Обычно маски не используются в чистом виде, а являются частью [Аспекта](#Аспект).

```c#
// Создание маски с условием наличия компонентов SomeCmp1 и SomeCmp2,
// и с условием отсутствия компонента SomeCmp3.
EcsMask mask = EcsMask.New(_world)
    // Inc - Условие наличия компонента.
    .Inc<SomeCmp1>()
    .Inc<SomeCmp2>()
    // Exc - Условие отсутствия компонента.
    .Exc<SomeCmp3>()
    .Build();
```

<details>
<summary>Статическая маска</summary>

`EcsMask` привязаны к конкретным экземплярам мира которые необходимо передавать в `EcsMask.New(world)`, но есть `EcsStaticMask` которую можно создать без привязки к миру.

``` c#
class SomeSystem : IEcsRun 
{
    // EcsStaticMask можно создавать в статических полях.
    static readonly EcsStaticMask _staticMask = EcsStaticMask.Inc<SomeCmp1>().Inc<SomeCmp2>().Exc<SomeCmp3>().Build();

    // ...
}
```
``` c#
// Конвертация в обычную маску.
EcsMask mask = _staticMask.ToMask(_world);
```

</details>

## Аспект

Пользовательские классы наследуемые от `EcsAspect`, описывающие наборы компонентов, с которыми работает система. Аспект одновременно выполняет две функции:
+ Маска — инициализирует и хранит [маску](#Маска), за счет чего может использоваться в запросах.
+ Кэш пулов — предоставляет быстрый доступ к пулам компонентов.


Проще говоря, аспект — это удобный способ описать "с какими сущностями я работаю и как получать их компоненты".


Пример:
``` c#
class Aspect : EcsAspect
{
    // Кешируется пул и тип Pose добавляется во включающее условие.
    public EcsPool<Pose> poses = Inc;
    // Кешируется пул и тип Velocity добавляется во включающее условие.
    public EcsPool<Velocity> velocities = Inc;
    // Кешируется пул и тип FreezedTag добавляется в исключающее условие.
    public EcsTagPool<FreezedTag> freezedTags = Exc;
}
```

Назначение статических свойств:
+ Inc — компонент должен быть у сущности (включающее условие) + кеширует пул
+ Exc — компонента не должно быть у сущности (исключающее условие) + кеширует пул
+ Opt — компонент может быть, но не влияет на фильтрацию (только кеширует пул для доступа)
+ Any — хотя бы один из компонентов с Any должен присутствовать + кеширует пул

<details>
<summary>Инициализация через метод (результат идентичен примеру выше):</summary>

``` c#
class Aspect : EcsAspect
{
    public EcsPool<Pose> poses;
    public EcsPool<Velocity> velocities;
    protected override void Init(Builder b)
    {
        poses = b.Inc<Pose>();
        velocities = b.Inc<Velocity>();
        b.Exc<FreezedTag>();
    }
}
```

</details>

<details>
<summary>Комбинирование аспектов</summary>

В аспекты можно добавлять другие аспекты, тем самым комбинируя их. Маски так же будут скомбинированы.
``` c#
class Aspect : EcsAspect
{
    public OtherAspect1 otherAspect1;
    public OtherAspect2 otherAspect2;
    public EcsPool<Pose> poses;
 
    protected override void Init(Builder b)
    {
        // Комбинирует с SomeAspect1.
        otherAspect1 = b.Combine<OtherAspect1>(1);
        // Хотя для OtherAspect1 метод Combine был вызван раньше, сначала будет скомбинирован с OtherAspect2, так как по умолчанию order = 0.
        otherAspect2 = b.Combine<OtherAspect2>();
        // Если в OtherAspect1 или в OtherAspect2 было условие b.Exc<Pose>() тут оно будет заменено на b.Inc<Pose>().
        poses = b.Inc<Pose>();
    }
}
```
Если будут конфликтующие ограничения у комбинируемых аспектов, то новые ограничения будут заменять добавленные ранее. Ограничения корневого аспекта всегда заменяют ограничения из добавленных аспектов. Визуальный пример комбинации ограничений:
| | cmp1 | cmp2 | cmp3 | cmp4 | cmp5 | разрешение конфликтных ограничений|
| :--- | :--- | :--- | :--- | :--- | :--- |:--- |
| OtherAspect2 | :heavy_check_mark: | :x: | :heavy_minus_sign: | :heavy_minus_sign: | :heavy_check_mark: | |
| OtherAspect1 | :heavy_minus_sign: | :heavy_check_mark: | :heavy_minus_sign: | :x: | :heavy_minus_sign: | Для `cmp2` будет выбрано :heavy_check_mark: |
| Aspect | :x: | :heavy_minus_sign: | :heavy_minus_sign: | :heavy_minus_sign: | :heavy_check_mark: | Для `cmp1` будет выбрано :x: |
| Итоговые ограничения | :x: | :heavy_check_mark: | :heavy_minus_sign: | :x: | :heavy_check_mark: | |

</details>

## Запросы
Запросы позволяют отфильтровать и получать коллекции сущностей, удовлетворяющих заданным условиям. Основной метод — `Where`, который фильтрует по маске компонентов и имеет несколько перегрузок:
+ `EcsWorld.Where<TAspect>(out TAspect aspect)` - Фильтрация по маске, определённой в аспекте, плюс получение самого аспекта с закешированными пулами.
+ `EcsWorld.Where(EcsMask mask)` - Обычная фильтрация по маске;

`Where` можно вызывать не только у мира, но и у любых коллекций фреймворка (в этом плане Where чем-то похож на аналогичный из Linq). Также доступны перегрузки для сортировки сущностей с помощью `Comparison<int>`. 

Пример системы:
``` c#
public class SomeDamageSystem : IEcsRun, IEcsInject<EcsDefaultWorld>
{
    class Aspect : EcsAspect
    {
        public EcsPool<Health> healths = Inc;
        public EcsPool<DamageSignal> damageSignals = Inc;
        public EcsTagPool<IsInvulnerable> isInvulnerables = Exc;
        // Наличие или отсутствие этого компонента не проверяется.
        public EcsTagPool<IsDiedSignal> isDiedSignals = Opt;
    }
    EcsDefaultWorld _world;
    public void Run()
    {
        // Запрашиваем сущности удовлетворяющее маске из Aspect
        foreach (var e in _world.Where(out Aspect a))
        {
            // Сюда попадают сущности с компонентами Health, DamageSignal и без IsInvulnerable.
            ref var health = ref a.healths.Get(e);
            if(health.points > 0)
            {
                health.points -= a.damageSignals.Get(e).points;
                if(health.points <= 0)
                { // Создаем сигнал другим системам о том что сущность умерла.
                    a.isDiedSignals.TryAdd(e);
                }
            }
        }
    }
    public void Inject(EcsDefaultWorld world) => _world = world;
}
```

> Имеется [Расширение](#расширения) упрощающее синтаксис запросов и обращения к компонентам - [Упрощенный синтаксис](https://github.com/DCFApixels/DragonECS-AutoInjections).
 
## Коллекции

### EcsSpan
`ref struct` коллекция сущностей, доступная только для чтения. Состоит из ссылки на массив, длинны и идентификатора мира. Аналог `ReadOnlySpan<int>`.
``` c#
// Запрос Where возвращает сущности в виде EcsSpan.
EcsSpan es = _world.Where(out Aspect a);
// Итерироваться можно с помощью `foreach` и `for`.
foreach (var e in es)
{
    // ...
}
for (int i = 0; i < es.Count; i++)
{
    int e = es[i];
    // ...
}
```
> Хотя `EcsSpan` является просто массивом, в нем не допускается дублирование сущностей. 

### EcsGroup
Вспомогательная коллекция основанная на Sparse Set для хранения множества сущностей с `O(1)` операциями добавления/удаления/проверки и т.д.
``` c#
// Получаем новую группу. EcsWorld содержит в себе пул групп,
// поэтому будет переиспользована свободная или создана новая.
EcsGroup group = EcsGroup.New(_world);
// Освобождаем группу.
group.Dispose();
```
``` c#
// Добавляем сущность entityID.
group.Add(entityID);
// Проверяем наличие сущности entityID.
group.Has(entityID);
// Удаляем сущность entityID.
group.Remove(entityID);
```
``` c#
// Запрос WhereToGroup возвращает сущности в виде группы только для чтения EcsReadonlyGroup.
EcsReadonlyGroup group = _world.WhereToGroup(out Aspect a);
// Итерироваться можно с помощью `foreach` и `for`.
foreach (var e in group) 
{ 
    // ...
}
for (int i = 0; i < group.Count; i++)
{
    int e = group[i];
    // ...
}
```
Группы являются множествами и реализуют интерфейс `ISet<int>`. Редактирующие методы имеет 2 варианта, с записью результата в groupA, либо с возвращением новой группы. 
                                
``` c#
// Объединение groupA и groupB.
groupA.UnionWith(groupB);
EcsGroup newGroup = EcsGroup.Union(groupA, groupB);

// Пересечение groupA и groupB.
groupA.IntersectWith(groupB);
EcsGroup newGroup = EcsGroup.Intersect(groupA, groupB);

// Разность groupA и groupB.
groupA.ExceptWith(groupB);
EcsGroup newGroup = EcsGroup.Except(groupA, groupB);

// Симметрическая разность groupA и groupB.
groupA.SymmetricExceptWith(groupB);
EcsGroup newGroup = EcsGroup.SymmetricExcept(groupA, groupB);

// Разница всех сущностей в мире и groupA.
groupA.Inverse();
EcsGroup newGroup = EcsGroup.Inverse(groupA);
```

## Корень ECS
Это пользовательский класс который является точкой входа для ECS. Основное назначение инициализация, запуск систем на каждый Update движка и освобождение ресурсов по окончанию использования.
### Пример для Unity
``` c#
using DCFApixels.DragonECS;
using UnityEngine;
public class EcsRoot : MonoBehaviour
{
    private EcsPipeline _pipeline;
    private EcsDefaultWorld _world;
    private void Start()
    {
        // Создание мира для сущностей и компонентов.
        _world = new EcsDefaultWorld();
        // Создание пайплайна для систем.
        _pipeline = EcsPipeline.New()
            // Добавление систем.
            // .Add(new SomeSystem1())
            // .Add(new SomeSystem2())
            // .Add(new SomeSystem3())

            // Внедрение мира в системы.
            .Inject(_world)
            // Прочие внедрения.
            // .Inject(SomeData)

            // Завершение построения пайплайна.
            .Build();
        // Инициализация пайплайна и запуск IEcsPreInit.PreInit()
        // и IEcsInit.Init() у всех добавленных систем.
        _pipeline.Init();
    }
    private void Update()
    {
        // Запуск IEcsRun.Run() у всех добавленных систем.
        _pipeline.Run();
    }
    private void OnDestroy()
    {
        // Запускает IEcsDestroy.Destroy() у всех добавленных систем.
        _pipeline.Destroy();
        _pipeline = null;
        // Обязательно удалять миры которые больше не будут использованы.
        _world.Destroy();
        _world = null;
    }
}
```
### Общий пример
``` c#
using DCFApixels.DragonECS;
public class EcsRoot
{
    private EcsPipeline _pipeline;
    private EcsDefaultWorld _world;
    // Инициализация окружения.
    public void Init()
    {
        //Создание мира для сущностей и компонентов.
        _world = new EcsDefaultWorld();
        //Создание пайплайна для систем.
        _pipeline = EcsPipeline.New()
            // Добавление систем.
            // .Add(new SomeSystem1())
            // .Add(new SomeSystem2())
            // .Add(new SomeSystem3())

            // Внедрение мира в системы.
            .Inject(_world)
            // Прочие внедрения.
            // .Inject(SomeData)

            // Завершение построения пайплайна.
            .Build();
        // Инициализация пайплайна и запуск IEcsPreInit.PreInit()
        // и IEcsInit.Init() у всех добавленных систем.
        _pipeline.Init();
    }

    // Update-цикл движка.
    public void Update()
    {
        // Запуск IEcsRun.Run() у всех добавленных систем.
        _pipeline.Run();
    }

    // Очистка окружения.
    public void Destroy()
    {
        // Запускает IEcsDestroy.Destroy() у всех добавленных систем.
        _pipeline.Destroy();
        _pipeline = null;
        // Обязательно удалять миры которые больше не будут использованы.
        _world.Destroy();
        _world = null;
    }
}
```

</br>

# Многопоточность

### Принцип работы
DragonECS поддерживает мультипоточность, но с соблюдением некоторых правил:
* Чтение (получение компонентов, итерация) может выполняться параллельно, если гарантировать отсутствие изменений.
* Структурные изменения (создание/удаление сущностей, добавление/удаление компонентов) не потокобезопасны и должны выполняться синхронизированно.
* Отдельные миры могут обрабатываться изолированно в отдельных потоках, включая структурные изменения, так как каждый мир имеет собственное состояние. Получение синглтон-компонентов мира потокобезопасно, несмотря на общее статическое хранилище.

Для параллельной итерации реализованы два подхода:

* Classic Threads – отдельное расширение для работы с потоками (подробнее см. [ClassicThreads](https://github.com/DCFApixels/DragonECS-ClassicThreads)).
* Unity Jobs – встроенная поддержка через Native‑представления пулов EcsValuePool<T>.

### Пример с Unity Jobs
Получаем список сущностей через WhereUnsafe (вне джобы), затем передаём его в параллельную джобу для обработки:
```c#
EcsWorld _world;
class Aspect : EcsAspect
{
    // Пул для unmanaged компонентов.
    public EcsValuePool<Cmp> Cmps = Inc;
}
public void Run()
{
    var job = new Job()
    {
        // Идентично Where, но возвращает unmanaged список сущностей.
        Entities = _world.WhereUnsafe(out Aspect a),
        // Конвертация пула в unmanaged версию
        Cmps = a.Cmps.AsNative(),
        X = 10f,
    };
    JobHandle jobHandle = job.Schedule(job.Entities.Count, 64);
    jobHandle.Complete();
}
```
```c#
// Unmanaged компонент.
public struct Cmp : IEcsValueComponent
{
    public float A;
}
private struct Job : IJobParallelFor
{
    public EcsUnsafeSpan Entities;
    public NativeEcsValuePool<Cmp> Cmps;
    public float X;
    public Job(EcsUnsafeSpan entities, float x)
    {
        Entities = entities;
        X = x;
    }
    public void Execute(int index)
    {
        var e = Entities[index];
        Cmps[e].A += X;
    }
}
```

### Отладка
Для выявления мест, где происходит конкурентная модификация, используйте блокировки пулов (только в Debug):
```c#
// Блокировка пула — запрещает структурные изменения (Add/Del) для этого типа компонента.
world.LockPool_Debug<SomeComponent>();   

// Попытка добавления компонента вызовет исключение в Debug сборке.
world.GetPool<SomeComponent>().Add(entityID_1)

// Чтение (Get) при этом работает без ограничений.
world.GetPool<SomeComponent>().Get(entityID_2)

// Снятие блокировки.
world.UnlockPool_Debug<SomeComponent>();

// Теперь Add снова разрешён.
world.GetPool<SomeComponent>().Add(entityID_1)
```

</br>

# Debug
Фреймворк предоставляет дополнительные инструменты для отладки и логирования, не зависящие от среды. Так же многие типы имеют свой DebuggerProxy для более информативного отображения в IDE.
## Мета-Атрибуты
По умолчанию мета-атрибуты не имеют применения, но используются в интеграциях с движками для задания отображения в отладочных инструментах и редакторах. А так же могут быть использованы для генерации автоматической документации.
``` c#
using DCFApixels.DragonECS;

// Задает пользовательское название типа, по умолчанию используется имя типа.
[MetaName("SomeComponent")]

// Используется для группировки типов.
[MetaGroup("Abilities", "Passive", ...)] // или [MetaGroup("Abilities/Passive/")]

// Задает цвет типа в RGB кодировке, где каждый канал принимает значение от 0 до 255, по умолчанию белый. 
[MetaColor(MetaColor.Red)] // или [MetaColor(255, 0, 0)]
 
// Добавляет описание типу.
[MetaDescription("The quick brown fox jumps over the lazy dog")] 

// Добавляет строковый уникальный идентификатор.
[MetaID("8D56F0949201D0C84465B7A6C586DCD6")] // Строки должны быть уникальными, и не допускают символы ,<> .
 
// Добавляет строковые теги.
[MetaTags("Tag1", "Tag2", ...)] // [MetaTags(MetaTags.HIDDEN))] чтобы скрыть в редакторе 
public struct Component : IEcsComponent { /* ... */ }
```
``` c#
// Получение мета-информации:
TypeMeta typeMeta = someComponent.GetMeta();
// или
TypeMeta typeMeta = pool.ComponentType.ToMeta();

var name = typeMeta.Name; // [MetaName]
var group = typeMeta.Group; // [MetaGroup]
var color = typeMeta.Color; // [MetaColor]
var description = typeMeta.Description; // [MetaDescription]
var metaID = typeMeta.MetaID; // [MetaID]
var tags = typeMeta.Tags; // [MetaTags]
```
> Для автоматической генерации уникальных идентификаторов MetaID есть метод `MetaID.GenerateNewUniqueID()` и [Браузерный генератор](https://dcfapixels.github.io/DragonECS-MetaID_Generator_Online/)

<details>
<summary>[MetaProxy]</summary>

`[MetaProxy(typeof(MetaProxyType))]` атрибут для гибкой настройки метаданных. Он позволяет обходить ограничения обычных атрибутов (например, невозможность передавать в них неконстантные данные) и задавать метаданные программно. Кроме того, метаданные, полученные через `MetaProxy`, наследуются.

API напоминает `[DebuggerTypeProxy]`, но вместо экземпляра объекта принимает тип `Type`. А класс для `MetaProxy` должен наследовать `MetaProxyBase`.

Пример использования:

``` c#
// Применение атрибута
[MetaProxy(typeof(UnityComponent<>.MetaProxy))]
// В данном примере UnityComponent оборачивает компонент Unity
public struct UnityComponent<T> where T : Component
{
    // ...

    // Реализация MetaProxyBase. MetaProxy копирует метаданные оборачиваемого типа,
    // чтобы в инспекторе Unity отображалась его мета.
    private class MetaProxy : MetaProxyBase
    {
        protected TypeMeta Meta = typeof(T).GetMeta();
        public override string Name { get { return Meta?.Name; } }
        public override MetaColor? Color { get { return Meta != null && Meta.IsCustomColor ? Meta.Color : null; } }
        public override MetaGroup Group { get { return Meta?.Group; } }
        public override MetaDescription Description { get { return Meta?.Description; } }
        public override IEnumerable<string> Tags { get { return Meta?.Tags; } }
        public MetaProxy(Type type) : base(type) { }
    }
}
```

</details>

## EcsDebug
Вспомогательный тип с набором методов для отладки и логирования. Реализован как статический класс вызывающий методы Debug-сервисов. Debug-сервисы - это посредники между EcsDebug и инструментами отладки среды. Такая реализация позволяет не изменяя отладочный код, менять его поведение или переносить проект в другие среды, достаточно только реализовать соответствующий Debug-сервис.

``` c#
// Вывод лога.
EcsDebug.Print("Message");

// Вывод лога с тегом.
EcsDebug.Print("Tag", "Message");

// Прерывание игры.
EcsDebug.Break();

// Установка другого Debug-Сервиса.
EcsDebug.Set<OtherDebugService>();
```

> По умолчанию используется `DefaultDebugService` который выводит логи в консоль. Для реализации пользовательского создайте класс наследуемый от `DebugService` и реализуйте абстрактные члены класса.

> `EcsDebug` потокобезопасен, за счет того что каждый поток использует свой изолированный экземпляр сервиса. Экземпляры для потоков создаются в абстрактном методе `DebugService.CreateThreadInstance`.

## Профилирование
За реализацию профайлера так же отвечает Debug-сервис. Для выделения участка кода используется `EcsProfilerMarker`;
``` c#
// Создание маркера с именем SomeMarker.
private static readonly EcsProfilerMarker _marker = new EcsProfilerMarker("SomeMarker");
```
``` c#
_marker.Begin();
// Код для которого замеряется скорость.
_marker.End();

// или

using (_marker.Auto())
{
    // Код для которого замеряется скорость.
}
```
> `DefaultDebugService` использует реализацию на основе `Stopwatch` и выводом в консоль.

</br>

# Define Symbols
+ `DRAGONECS_DISABLE_POOLS_EVENTS` - Выключает реактивное поведение в пулах. Рекомендуется для повышения производительности, когда реактивное поведение не требуется.
+ `DRAGONECS_ENABLE_DEBUG_SERVICE` - Включает работу EcsDebug в релизном билде.
+ `DRAGONECS_STABILITY_MODE` - В Debug‑сборках не валидные операции вызывают исключения. В Release эти проверки отключены ради производительности. Определение этого макроса возвращает их в Release, но вместо исключений применяет мягкую обработку. Такой компромисс ускоряет разработку и делает код более устойчивым к ошибкам, ценой небольшого снижения производительности во время выполнения.
+ `DRAGONECS_DISABLE_CATH_EXCEPTIONS` - Выключает поведение по умолчанию по обработке исключений. По умолчанию фреймворк будет ловить исключения с выводом информации из исключений через EcsDebug и продолжать работу.
+ `REFLECTION_DISABLED` - Полностью ограничивает работу фреймворка с Reflection. Нужно для Native AOT в reflection free режиме.
+ `DISABLE_DEBUG` - Для среды, где не поддерживается ручное отключение DEBUG, например Unity.

</br>

# Расширение фреймворка
Дополнительные инструменты полезные для создания расширений.

## Конфиги
Конструкторы классов `EcsWorld` и `EcsPipeline` могут принимать контейнеры конфигов реализующие интерфейс `IConfigContainer` или `IConfigContainerWriter`. С помощью этих контейнеров можно передавать данные и зависимости. Встроенная реализация контейнера - `ConfigContainer`, но можно так же использовать свою реализацию.</br>
Пример использования конфигов для мира:
``` c#
var configs = new ConfigContainer()
    .Set(new EcsWorldConfig(entitiesCapacity: 2000, poolsCapacity: 2000)
    .Set(new SomeDataA(/* ... */))
    .Set(new SomeDataB(/* ... */));
EcsDefaultWorld _world = new EcsDefaultWorld(configs);
// ...
var _someDataA = _world.Configs.Get<SomeDataA>();
var _someDataB = _world.Configs.Get<SomeDataB>();
```
Пример использования конфигов для пайплайна:
``` c#
_pipeline = EcsPipeline.New()// аналогично _pipeline = EcsPipeline.New(new ConfigContainer())
    .Configs.Set(new SomeDataA(/* ... */))
    .Configs.Set(new SomeDataB(/* ... */))
    // ...
    .BuildAndInit();
// ...
var _someDataA = _pipeline.Configs.Get<SomeDataA>();
var _someDataB = _pipeline.Configs.Get<SomeDataB>();
```

## Компоненты Мира
С помощью компонентов можно прикреплять дополнительные данные к мирам. Компонентами мира могут быть типы `struct` и `class`. `Get` возвращает ссылку на хранимое значение.

Компоненты ссылочного типа изначально равны `null`, поэтому пользователь должен присвоить им экземпляр. События жизненного цикла `IEcsWorldComponent<T>` поддерживаются только для `struct`-компонентов. Если ссылочный тип реализует этот интерфейс, при его регистрации выводится предупреждение, а события жизненного цикла игнорируются.

Хранилище каждого типа общее для всех миров. После регистрации этого типа в любом мире получайте `ref` заново: при расширении массив может быть заменён. После освобождения компонента или уничтожения мира ссылку использовать нельзя. Ссылки, переданные в `Init` и `OnDestroy`, остаются актуальными при вложенных регистрациях: расширения схлопываются при выходе из внешнего callback этого типа, в том числе при исключении. Между потоками согласовывайте регистрацию того же типа с использованием внешних ссылок; потокобезопасность получения не продлевает срок действия возвращённого `ref`.

``` c#
// Получить компонент.
ref WorldComponent component = ref _world.Get<WorldComponent>();

// Или получить только для чтения.
ref readonly WorldComponent readOnlyComponent = ref _world.Read<WorldComponent>();
```

Реализация компонента-структуры:
``` c#
public struct WorldComponent
{
    // Данные.
}
```
Или:
``` c#
public struct WorldComponent : IEcsWorldComponent<WorldComponent>
{
    // Данные.
    void IEcsWorldComponent<WorldComponent>.Init(ref WorldComponent component, EcsWorld world)
    {
        // Действия при инициализации компонента. Вызывается до первого возвращения из EcsWorld.Get .
    }
    void IEcsWorldComponent<WorldComponent>.OnDestroy(ref WorldComponent component, EcsWorld world)
    {
        // Действия когда вызывается EcsWorld.Destroy.
        // Вызов OnDestroy, обязует пользователя вручную обнулять компонент, если это необходимо. 
        component = default;
    }
}
```

<details>
<summary>Пример использования</summary>

События интерфейса IEcsWorldComponent<T>, могут быть использованы для автоматической инициализации полей компонента, и освобождения ресурсов.
``` c#
public struct WorldComponent : IEcsWorldComponent<WorldComponent>
{
    private SomeClass _object; // Объект который будет утилизироваться.
    private SomeReusedClass _reusedObject; // Объект который будет переиспользоваться.
    public SomeClass Object => _object;
    public SomeReusedClass ReusedObject => _reusedObject;
    void IEcsWorldComponent<WorldComponent>.Init(ref WorldComponent component, EcsWorld world)
    {
        if (component._reusedObject == null)
            component._reusedObject = new SomeReusedClass();
        component._object = new SomeClass();
        // Теперь при получении компонента через EcsWorld.Get, _reusedObject и _object уже будут созданы.
    }
    void IEcsWorldComponent<WorldComponent>.OnDestroy(ref WorldComponent component, EcsWorld world)
    {
        // Утилизируем не нужный объект, и освобождаем ссылку на него, чтобы GC мог его собрать.
        component._object.Dispose();
        component._object = null;
        
        // Как вариант тут можно сделать сброс значений у переиспользуемого объекта.
        //component._reusedObject.Reset();
        
        // Так как в этом примере не нужно полное обнуление компонента, то строчка ниже не нужна.
        // component = default;
    }
}
```
</details>

> Компоненты и конфиги можно применять для создания расширений в связке с методами расширений.

</br>

# Проекты на DragonECS
## С исходниками:

<table>
  <tr>
    <td align="center">
      <a href="https://github.com/DCFApixels/3D-Platformer-DragonECS-Demo">
        3D Platformer (Example)
        <img src="https://github.com/user-attachments/assets/6aba814d-a70b-432f-a905-84d1b6872581" />
      </a> 
    </td>
    <td align="center">
      <a href="https://github.com/DCFApixels/LD_56_Tiny_Aliens">
        Tiny Aliens (Ludum Dare 56)
        <img src="https://github.com/user-attachments/assets/1a8f06ed-c68d-483a-b880-c9faaf7e0b5f" alt="screenshot">
      </a>
    </td>
  </tr>
  
  <tr></tr>

  <tr>
    <td align="center">
      <a href="https://github.com/Evileptic/Arkanoid">
        Arkanoid
        <img src="https://github.com/user-attachments/assets/bbdb4a7f-2f59-4a3a-ab51-a3e4fe0ad35e" alt="screenshot">
      </a> 
    </td>
    <td align="center">
      <a href="https://github.com/DCFApixels/asteroids">
        Asteroids
        <img src="https://github.com/user-attachments/assets/8697c817-8510-4c4e-b035-8097acddb499" alt="screenshot">
      </a> 
    </td>
  </tr>
</table>

## Опубликованные проекты:

<table>
  <tr>
    <td align="center">
      <a href="https://dcfapixels.github.io/Project8.html">
        Crystal Siege
        <img src="https://github.com/user-attachments/assets/1aa60a50-2668-4919-aca9-d6d2b980c3dd">
      </a> 
    </td>
    <td align="center">
      <a href="https://play.google.com/store/apps/details?id=com.CozyCaptain.SSD">
        Super Star Drop
        <img src="https://github.com/user-attachments/assets/99871eb1-c725-44fa-8da3-4a0e3b55081d" alt="screenshot">
      </a> 
    </td>
  </tr>

  <tr></tr>

  <tr>
    <td align="center">
      <a href="https://play.google.com/store/apps/details?id=com.ZlodeyStudios.OrdersMatter">
        Order matters
        <img src="https://github.com/user-attachments/assets/c55b2647-9b6e-4145-98ff-c3d094600fa1">
      </a> 
    </td>
    <td align="center">
      <a href="https://yandex.ru/games/app/206024?utm_source=game_popup_menu">
        Башенки Смерти
        <img src="https://github.com/user-attachments/assets/70fc55a0-c911-49f8-ba75-f503437f087f" alt="screenshot">
      </a> 
    </td>
  </tr>
</table>

</br>

 
# FAQ

## Как Выключать/Включать системы?
Напрямую — никак.
Обычно потребность выключить/включить систему появляется когда поменялось общее состояние игры, это может так же значить что нужно переключить сразу группу систем, все это в совокупности можно рассматривать как изменения процессов. Есть 2 решения：</br>
+ Если изменения процесса глобальные, то создать новый `EcsPipeline` и в цикле обновления движка запускать соответствующий пайплайн.
+ Разделить `IEcsRun` на несколько процессов и в цикле обновления движка запускать соответствующий процесс. Для этого создайте новый интерфейс процесса, раннер для запуска этого интерфейса и получайте раннер через `EcsPipeline.GetRunner<T>()`.
## Перечень рекомендаций [DragonECS-Vault](https://github.com/DCFApixels/DragonECS-Vault)
</br>

# Обратная связь
+ Discord (RU-EN) [https://discord.gg/kqmJjExuCf](https://discord.gg/kqmJjExuCf)
+ QQ (中文) [949562781](http://qm.qq.com/cgi-bin/qm/qr?_wv=1027&k=IbDcH43vhfArb30luGMP1TMXB3GCHzxm&authKey=s%2FJfqvv46PswFq68irnGhkLrMR6y9tf%2FUn2mogYizSOGiS%2BmB%2B8Ar9I%2Fnr%2Bs4oS%2B&noverify=0&group_code=949562781)

</br>

# Лицензия
MIT Лицензия: [Открыть](LICENSE.md)

</br></br></br>
</br></br></br>
</br></br></br>
</br></br></br>
</br></br></br>
</br></br></br>
<img width="0" src="https://github.com/user-attachments/assets/7bc29394-46d6-44a3-bace-0a3bae65d755"><!--Чтоб флаг подгружался в любом случае-->
