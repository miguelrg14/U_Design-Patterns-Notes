# 05 · Dependency Inversion

A watchtower must report six intruders. Fog comes in and radar goes blind.

**Problem.** The tower creates its own radar. The rule that matters, what to report, is tied to one device: no other sensor can be given to it, and a test cannot replace the radar.

**Solution.** The tower declares what it needs, ITargetSensor, and receives one in its constructor. Devices now depend on the tower's terms. Unlike Strategy, the point is not swapping algorithms but which side owns the abstraction. No container is needed.

**When not to use it.** Not for stable value types or the standard library, and not an interface for a class with one implementation and no testing need.

Scene: `05_DependencyInversion.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the principle

The tower makes its own radar.

![Without the principle](../../../../docs/screenshots/05_DependencyInversion_without.jpg)

```csharp
public sealed class NaiveWatchtower
{
    private readonly NaiveRadar radar
        = new NaiveRadar();

    // Scan
    foreach (Intruder intruder in intruders)
        if (radar.Detects(intruder))
            detected.Add(intruder);
}
```

```mermaid
classDiagram
    class NaiveWatchtower {
        <<policy>>
    }
    class NaiveRadar {
        <<detail>>
    }
    NaiveWatchtower ..> NaiveRadar : creates
```

## With the principle

The tower is given a sensor it defined.

![With the principle](../../../../docs/screenshots/05_DependencyInversion_with.jpg)

```csharp
public interface ITargetSensor
{
    bool Detects(Intruder intruder);
}

public Watchtower(ITargetSensor sensor)
    => this.sensor = sensor;

// Scan
foreach (Intruder intruder in intruders)
    if (sensor.Detects(intruder))
        detected.Add(intruder);
```

```mermaid
classDiagram
    class Watchtower {
        <<policy>>
    }
    class ITargetSensor {
        <<interface>>
    }
    class RadarSensor {
        <<detail>>
    }
    class SoundSensor {
        <<detail>>
    }
    Watchtower --> ITargetSensor : holds
    RadarSensor --|> ITargetSensor
    SoundSensor --|> ITargetSensor
```
