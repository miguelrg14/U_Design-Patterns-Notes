# U_Design-Patterns-Notes

A playable gallery of the five **SOLID** principles, the 22 classic **design patterns** and eight **game patterns**, made with Unity and C#.
Each one is a small game scene that runs **without** and **with** the idea, so you can see what breaks and what it fixes.

![Menu of the gallery](docs/screenshots/00_Menu.jpg)

In every scene there is:

- a switch between the naive version and the one with the pattern, with the same situation in both;
- numbers that compare them (wrong tiles after an undo, memory used, oxygen lost...);
- a class diagram that lights up when a class does something;
- a note with the problem, the solution and **when not to use it**, plus the code that matters.

For example, Mediator: a siren that must keep a gate shut. On the left the lever opens it during the alarm, because nobody
told the lever about the siren. On the right the director decides.

| Without the pattern | With the pattern |
|---|---|
| ![Mediator, without](docs/screenshots/21_Mediator_without.jpg) | ![Mediator, with](docs/screenshots/21_Mediator_with.jpg) |

## The demos

Click a picture to read the notes of that demo, with both versions side by side.

### SOLID principles

<table>
<tr>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/01_SingleResponsibility/README.md"><img src="docs/screenshots/01_SingleResponsibility_with.jpg" alt="Single Responsibility"></a><br><sub><b>01</b> · Single Responsibility</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/02_OpenClosed/README.md"><img src="docs/screenshots/02_OpenClosed_with.jpg" alt="Open/Closed"></a><br><sub><b>02</b> · Open/Closed</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/03_LiskovSubstitution/README.md"><img src="docs/screenshots/03_LiskovSubstitution_with.jpg" alt="Liskov Substitution"></a><br><sub><b>03</b> · Liskov Substitution</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/04_InterfaceSegregation/README.md"><img src="docs/screenshots/04_InterfaceSegregation_with.jpg" alt="Interface Segregation"></a><br><sub><b>04</b> · Interface Segregation</sub></td>
</tr>
<tr>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/05_DependencyInversion/README.md"><img src="docs/screenshots/05_DependencyInversion_with.jpg" alt="Dependency Inversion"></a><br><sub><b>05</b> · Dependency Inversion</sub></td>
</tr>
</table>

### Creational patterns

<table>
<tr>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/06_FactoryMethod/README.md"><img src="docs/screenshots/06_FactoryMethod_with.jpg" alt="Factory Method"></a><br><sub><b>06</b> · Factory Method</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/07_AbstractFactory/README.md"><img src="docs/screenshots/07_AbstractFactory_with.jpg" alt="Abstract Factory"></a><br><sub><b>07</b> · Abstract Factory</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/08_Builder/README.md"><img src="docs/screenshots/08_Builder_with.jpg" alt="Builder"></a><br><sub><b>08</b> · Builder</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/09_Prototype/README.md"><img src="docs/screenshots/09_Prototype_with.jpg" alt="Prototype"></a><br><sub><b>09</b> · Prototype</sub></td>
</tr>
<tr>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/10_Singleton/README.md"><img src="docs/screenshots/10_Singleton_with.jpg" alt="Singleton"></a><br><sub><b>10</b> · Singleton</sub></td>
</tr>
</table>

### Structural patterns

<table>
<tr>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/11_Adapter/README.md"><img src="docs/screenshots/11_Adapter_with.jpg" alt="Adapter"></a><br><sub><b>11</b> · Adapter</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/12_Bridge/README.md"><img src="docs/screenshots/12_Bridge_with.jpg" alt="Bridge"></a><br><sub><b>12</b> · Bridge</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/13_Composite/README.md"><img src="docs/screenshots/13_Composite_with.jpg" alt="Composite"></a><br><sub><b>13</b> · Composite</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/14_Decorator/README.md"><img src="docs/screenshots/14_Decorator_with.jpg" alt="Decorator"></a><br><sub><b>14</b> · Decorator</sub></td>
</tr>
<tr>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/15_Facade/README.md"><img src="docs/screenshots/15_Facade_with.jpg" alt="Facade"></a><br><sub><b>15</b> · Facade</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/16_Flyweight/README.md"><img src="docs/screenshots/16_Flyweight_with.jpg" alt="Flyweight"></a><br><sub><b>16</b> · Flyweight</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/17_Proxy/README.md"><img src="docs/screenshots/17_Proxy_with.jpg" alt="Proxy"></a><br><sub><b>17</b> · Proxy</sub></td>
</tr>
</table>

### Behavioural patterns

<table>
<tr>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/18_ChainOfResponsibility/README.md"><img src="docs/screenshots/18_ChainOfResponsibility_with.jpg" alt="Chain of Responsibility"></a><br><sub><b>18</b> · Chain of Responsibility</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/19_Command/README.md"><img src="docs/screenshots/19_Command_with.jpg" alt="Command"></a><br><sub><b>19</b> · Command</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/20_Iterator/README.md"><img src="docs/screenshots/20_Iterator_with.jpg" alt="Iterator"></a><br><sub><b>20</b> · Iterator</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/21_Mediator/README.md"><img src="docs/screenshots/21_Mediator_with.jpg" alt="Mediator"></a><br><sub><b>21</b> · Mediator</sub></td>
</tr>
<tr>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/22_Memento/README.md"><img src="docs/screenshots/22_Memento_with.jpg" alt="Memento"></a><br><sub><b>22</b> · Memento</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/23_Observer/README.md"><img src="docs/screenshots/23_Observer_with.jpg" alt="Observer"></a><br><sub><b>23</b> · Observer</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/24_State/README.md"><img src="docs/screenshots/24_State_with.jpg" alt="State"></a><br><sub><b>24</b> · State</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/25_Strategy/README.md"><img src="docs/screenshots/25_Strategy_with.jpg" alt="Strategy"></a><br><sub><b>25</b> · Strategy</sub></td>
</tr>
<tr>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/26_TemplateMethod/README.md"><img src="docs/screenshots/26_TemplateMethod_with.jpg" alt="Template Method"></a><br><sub><b>26</b> · Template Method</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/27_Visitor/README.md"><img src="docs/screenshots/27_Visitor_with.jpg" alt="Visitor"></a><br><sub><b>27</b> · Visitor</sub></td>
</tr>
</table>

### All together: Lantern Keep

<a href="Project/Assets/DesignPatterns/28_LanternKeep/README.md"><img src="docs/screenshots/28_LanternKeep_with.jpg" alt="Lantern Keep"></a>

A small tower defence of five waves that uses seven patterns, each one for a need of the game: Facade, State, Command,
Decorator, Strategy, Observer and Memento. Its notes also say which patterns were left out, and why.

### Game patterns

Not in the classic catalogue, but common inside games and engines.

<table>
<tr>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/29_GameLoop/README.md"><img src="docs/screenshots/29_GameLoop_with.jpg" alt="Game Loop"></a><br><sub><b>29</b> · Game Loop</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/30_ObjectPool/README.md"><img src="docs/screenshots/30_ObjectPool_with.jpg" alt="Object Pool"></a><br><sub><b>30</b> · Object Pool</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/31_Component/README.md"><img src="docs/screenshots/31_Component_with.jpg" alt="Component"></a><br><sub><b>31</b> · Component</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/32_EventQueue/README.md"><img src="docs/screenshots/32_EventQueue_with.jpg" alt="Event Queue"></a><br><sub><b>32</b> · Event Queue</sub></td>
</tr>
<tr>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/33_DirtyFlag/README.md"><img src="docs/screenshots/33_DirtyFlag_with.jpg" alt="Dirty Flag"></a><br><sub><b>33</b> · Dirty Flag</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/34_DoubleBuffer/README.md"><img src="docs/screenshots/34_DoubleBuffer_with.jpg" alt="Double Buffer"></a><br><sub><b>34</b> · Double Buffer</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/35_SpatialPartition/README.md"><img src="docs/screenshots/35_SpatialPartition_with.jpg" alt="Spatial Partition"></a><br><sub><b>35</b> · Spatial Partition</sub></td>
<td align="center" valign="top" width="25%"><a href="Project/Assets/DesignPatterns/36_ServiceLocator/README.md"><img src="docs/screenshots/36_ServiceLocator_with.jpg" alt="Service Locator"></a><br><sub><b>36</b> · Service Locator</sub></td>
</tr>
</table>

## How to run it

- **Unity 6000.7.0f1**, Universal Render Pipeline. Add the `Project` folder in Unity Hub
  (*Add > Add project from disk*).
- Open `Assets/DesignPatterns/_Common/Scenes/00_Menu.unity` and press Play.

| Key | Action |
|---|---|
| Tab | Switch between without and with |
| N / B | Next / previous demo |
| R | Reset the demo |
| H | Hide the side panels |
| M | Menu |

## How it is built

```
Project/Assets/DesignPatterns/
  NN_Name/
    Core/    the pattern, in plain C#
    Demo/    the Unity side: stage, controls, texts and diagram
    Tests/   NUnit tests of the core
    README.md
  _Common/   shared stage, panels, menu and editor tools
CoreTests/   .NET projects that compile and test every Core folder without Unity
```

- **The patterns do not know about Unity.** All the `Core` folders form one assembly with `noEngineReferences`, so a
  `using UnityEngine` there does not compile. They can be read, tested and reused on their own.
- **The naive versions are real code too.** They live in `Core` with the prefix `Naive`, and the tests also
  check their defect. The exception is Bridge, whose defect is the classes that nobody wrote.
- **The names in the diagrams are the names in the code**, so a class can be searched for and found.
- **The art is made of Unity primitives**, created from code. There are no imported models or textures.
- **Scenes and notes are generated.** *Tools > Design Patterns > Build Gallery* rebuilds every scene, the build settings and the README of each demo,
  from the text that the demo itself shows.

### Adding a demo

1. Copy the layout of an existing folder and use the namespace `DesignPatterns.Dnn_Name`.
2. Write a class that extends `DemoBase`: `Describe()` returns the texts and diagrams, `Build()` creates the stage.
3. Run *Tools > Design Patterns > Build Gallery*.

## Tests

The core tests need only the .NET 8 SDK, and run on GitHub Actions on every push:

```
dotnet test CoreTests/Tests/Tests.csproj
```

The same tests appear in Unity, in *Window > General > Test Runner > EditMode*.

## Builds

`.github/workflows/build.yml` builds the web version for GitHub Pages on every push to `main`, and a Windows build attached to
a release on every `v*` tag. It needs the repository secrets `UNITY_LICENSE`, `UNITY_EMAIL` and `UNITY_PASSWORD`, and
*Settings > Pages > Source* set to *GitHub Actions*.

## Further reading

The list of classic patterns follows the [catalogue of Refactoring.Guru](https://refactoring.guru/design-patterns/catalog), and
the game patterns are all in [Game Programming Patterns](https://gameprogrammingpatterns.com/) by Robert Nystrom: two good places
to read about them in depth. The examples, code, texts and diagrams here are original.

## Licence

[MIT](LICENSE)
