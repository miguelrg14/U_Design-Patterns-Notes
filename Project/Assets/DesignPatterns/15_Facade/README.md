# 15 · Facade

Launching needs four subsystems in order. The captain and the autopilot both do it.

**Problem.** Each client writes the sequence itself and must know all four subsystems. The autopilot copy forgot the airlock and launches with the hatch open.

**Solution.** LaunchControl offers one call, Launch, and keeps the order in one place. The subsystems stay public and do not know it. An Adapter fits one object to an expected interface; a Facade is a new, simpler one over many. Unlike a Mediator, the parts never talk back to it.

**When not to use it.** Do not use it to hide a design that needs simplifying, and do not let it grow into the class that holds every operation in the game.

Scene: `15_Facade.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Two clients, two copies of the launch sequence.

![Without the pattern](../../../../docs/screenshots/15_Facade_without.jpg)

```csharp
// NaiveAutopilot, no airlock anywhere
public LaunchResult Engage(
    string destination)
{
    var result = new LaunchResult();
    result.Add(nameof(PowerGrid),
        "power on", power.Start());
    result.Add(nameof(Navigation),
        "course plotted",
        navigation.Plot(destination));
    result.Add(nameof(MainEngines),
        "engines lit", engines.Ignite());
    return result;
}
```

```mermaid
classDiagram
    class NaiveCaptainButton {
        <<client>>
    }
    class NaiveAutopilot {
        <<client>>
    }
    class PowerGrid {
        <<subsystem>>
    }
    class Airlock {
        <<subsystem>>
    }
    class Navigation {
        <<subsystem>>
    }
    class MainEngines {
        <<subsystem>>
    }
    NaiveCaptainButton ..> PowerGrid : uses
    NaiveCaptainButton ..> Airlock : uses
    NaiveCaptainButton ..> Navigation : uses
    NaiveCaptainButton ..> MainEngines : uses
    NaiveAutopilot ..> PowerGrid : uses
    NaiveAutopilot ..> Navigation : uses
    NaiveAutopilot ..> MainEngines : uses
```

## With the pattern

Both clients call one method on the facade.

![With the pattern](../../../../docs/screenshots/15_Facade_with.jpg)

```csharp
// LaunchControl
public LaunchResult Launch(
    string destination)
{
    var result = new LaunchResult();
    result.Add(nameof(PowerGrid),
        "power on", power.Start());
    result.Add(nameof(Airlock),
        "airlock closed", airlock.Close());
    // then navigation.Plot, engines.Ignite
    return result;
}
```

```mermaid
classDiagram
    class LaunchControl {
        <<facade>>
    }
    class PowerGrid {
        <<subsystem>>
    }
    class Airlock {
        <<subsystem>>
    }
    class Navigation {
        <<subsystem>>
    }
    class MainEngines {
        <<subsystem>>
    }
    LaunchControl --> PowerGrid : holds
    LaunchControl --> Airlock : holds
    LaunchControl --> Navigation : holds
    LaunchControl --> MainEngines : holds
```
