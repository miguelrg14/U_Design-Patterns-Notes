# 03 · Liskov Substitution

A patrol order walks a unit to the end of a 20 m track.

**Problem.** The base class promises that Advance moves the unit. The turret overrides it to do nothing. The patrol believes the promise and loops until a safety limit stops it.

**Solution.** Only units that can keep the promise implement IMovable, and its contract is written down. The turret is still a Unit, but it cannot be handed to the patrol, so the error moves to compile time.

**When not to use it.** This is not a ban on overriding. An override is fine when callers cannot be surprised by it: it keeps what the base type promised.

Scene: `03_LiskovSubstitution.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the principle

Every unit claims to walk; one of them does not.

![Without the principle](../../../../docs/screenshots/03_LiskovSubstitution_without.jpg)

```csharp
// NaiveTurret : NaiveWalker
public override void Advance(float metres)
    { }

// NaivePatrol
while (unit.Position < goal
    && steps < SafetyLimit)
{
    unit.Advance(Patrol.StepLength);
    steps++;
}
```

```mermaid
classDiagram
    class NaivePatrol {
        <<client>>
    }
    class NaiveWalker {
        <<base class>>
    }
    class NaiveScout {
        <<walks>>
    }
    class NaiveWagon {
        <<walks>>
    }
    class NaiveTurret {
        <<does not walk>>
    }
    NaivePatrol ..> NaiveWalker : uses
    NaiveScout --|> NaiveWalker
    NaiveWagon --|> NaiveWalker
    NaiveTurret --|> NaiveWalker
```

## With the principle

Only what can move is movable.

![With the principle](../../../../docs/screenshots/03_LiskovSubstitution_with.jpg)

```csharp
public interface IMovable
{
    float Position { get; }
    void Advance(float metres);
}

public sealed class Scout : Unit, IMovable
public sealed class Turret : Unit

// Patrol
while (unit.Position < goal)
{
    unit.Advance(StepLength);
    steps++;
}
```

```mermaid
classDiagram
    class Patrol {
        <<client>>
    }
    class IMovable {
        <<interface>>
    }
    class Unit {
        <<base class>>
    }
    class Scout {
        <<movable unit>>
    }
    class Wagon {
        <<movable unit>>
    }
    class Turret {
        <<unit only>>
    }
    Patrol ..> IMovable : uses
    Scout --|> IMovable
    Wagon --|> IMovable
    Turret --|> Unit
```
