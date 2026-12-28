# 33 · Dirty Flag

A crane move changes 5 parts. Green: worked out once. Red: many times. Amber: dirty.

**Problem.** A part's place comes from its parents. If every change updates its whole branch at once, the hooks are worked out again and again, and only the last result is used.

**Solution.** A change only marks the branch as dirty. The place is worked out when it is read, once. Unity marks a UI layout for a later rebuild: LayoutRebuilder.MarkLayoutForRebuild.

**When not to use it.** Not if each change needs its result at once, or the sum is cheap. A forgotten mark gives old data, a hard bug. The work arrives on the first read. A cache keeps results; the flag says one is old.

Scene: `33_DirtyFlag.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Each change recalculates its whole branch.

![Without the pattern](../../../../docs/screenshots/33_DirtyFlag_without.jpg)

```csharp
// NaiveNode
public void Turn(float degrees)
{
    angle = degrees;
    Recalculate();
}

// at the end of Recalculate
foreach (NaiveNode child in children)
    child.Recalculate();
```

```mermaid
classDiagram
    class DirtyFlagDemo {
        <<operator>>
    }
    class CraneLayout {
        <<parts list>>
    }
    class NaiveNode {
        <<node>>
    }
    class Pose {
        <<world result>>
    }
    class WorkCounter {
        <<counts work>>
    }
    DirtyFlagDemo ..> NaiveNode : change
    DirtyFlagDemo ..> CraneLayout : builds
    NaiveNode --> Pose : world
    NaiveNode ..> WorkCounter : count
```

## With the pattern

A change marks; a read recalculates.

![With the pattern](../../../../docs/screenshots/33_DirtyFlag_with.jpg)

```csharp
// CraneNode.MarkDirty
if (IsDirty) return;
IsDirty = true;
foreach (CraneNode child in children)
    child.MarkDirty();

// CraneNode.World
if (!IsDirty) return world;
Pose from = parent == null
    ? default : parent.World;
world = from.Child(x, y, angle);
IsDirty = false;
```

```mermaid
classDiagram
    class DirtyFlagDemo {
        <<operator>>
    }
    class CraneLayout {
        <<parts list>>
    }
    class CraneNode {
        <<node>>
    }
    class Pose {
        <<world result>>
    }
    class WorkCounter {
        <<counts work>>
    }
    DirtyFlagDemo ..> CraneNode : change
    DirtyFlagDemo ..> CraneLayout : builds
    CraneNode --> Pose : world
    CraneNode ..> WorkCounter : count
```
