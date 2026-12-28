# 31 · Component

A rescue robot must cross a pond, a chasm and a dark tunnel to reach a stranded cat.

**Problem.** With inheritance each robot is one class. A robot which floats, flies and lights needs one more class that copies code, because C# has a single base class.

**Solution.** The robot holds a list of parts, and each part answers for one ability. The robot does not know concrete parts. Unity's GameObject with MonoBehaviours is this pattern.

**When not to use it.** Not needed for a few fixed kinds of object. Parts that need each other talk through the owner, and their order can matter. Decorator wraps one object and keeps its interface; Strategy replaces one algorithm.

Scene: `31_Component.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

One class per kind of robot. None passes the whole course.

![Without the pattern](../../../../docs/screenshots/31_Component_without.jpg)

```csharp
class NaiveDroneRobot : NaiveRobot
{
    // pond line copied from the boat
    public override bool Handles(Zone zone)
        => zone == Zone.Pond
        || zone == Zone.Chasm;
}
```

```mermaid
classDiagram
    class CourseRun {
        <<asks the robot>>
    }
    class NaiveRobot {
        <<base class>>
    }
    class NaiveBoatRobot {
        <<floats>>
    }
    class NaiveDroneRobot {
        <<floats, flies>>
    }
    class NaiveMinerRobot {
        <<lamp>>
    }
    CourseRun ..> NaiveRobot : Handles
    NaiveBoatRobot --|> NaiveRobot
    NaiveDroneRobot --|> NaiveRobot
    NaiveMinerRobot --|> NaiveRobot
```

## With the pattern

One robot class. Switch parts on and off, even on the way.

![With the pattern](../../../../docs/screenshots/31_Component_with.jpg)

```csharp
// Robot
List<IRobotPart> parts;

public IRobotPart PartFor(Zone zone)
    => parts.Find(p => p.Handles(zone));

// Rotor : IRobotPart
public bool Handles(Zone zone)
    => zone == Zone.Chasm;
```

```mermaid
classDiagram
    class CourseRun {
        <<asks the robot>>
    }
    class Robot {
        <<owner>>
    }
    class IRobotPart {
        <<interface>>
    }
    class Hull {
        <<pond>>
    }
    class Rotor {
        <<chasm>>
    }
    class Lamp {
        <<tunnel>>
    }
    CourseRun ..> Robot : uses
    Robot --> IRobotPart : parts
    Hull --|> IRobotPart
    Rotor --|> IRobotPart
    Lamp --|> IRobotPart
```
