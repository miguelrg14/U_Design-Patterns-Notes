# 02 · Open/Closed

A spell shows its area on a 9x9 floor, then hits those tiles. A new shape, the ring, arrives late.

**Problem.** Each operation has its own switch over the shapes. Adding the ring means editing working code in every switch. One was forgotten: the ring is previewed and never hits.

**Solution.** A shape answers one question, Covers(dx, dy), and AreaAttack uses only that. A new shape is a new class: tested code stays closed, the set of shapes stays open. The mechanism is Strategy; the point here is the goal, adding a case without editing what already works.

**When not to use it.** Do not guess extension points. Wait for the second or third real variation before adding an interface; until then a switch is easier to read.

Scene: `02_OpenClosed.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the principle

An enum and two switches that must stay in step.

![Without the principle](../../../../docs/screenshots/02_OpenClosed_without.jpg)

```csharp
// Preview
switch (shape)
{
    case NaiveShape.Square: /* ... */
    case NaiveShape.Cross:  /* ... */
    case NaiveShape.Ring:
        covers = Math.Max(dx, dy) == 2;
        break;
    default: covers = false; break;
}

// Hit: same switch, without Ring
    default: covers = false; break;
```

```mermaid
classDiagram
    class NaiveAreaAttack {
        <<two switches>>
    }
    class NaiveShape {
        <<enum>>
    }
    NaiveAreaAttack ..> NaiveShape : uses
```

## With the principle

The attack is closed; new shapes plug in.

![With the principle](../../../../docs/screenshots/02_OpenClosed_with.jpg)

```csharp
public interface IAreaShape
{
    bool Covers(int dx, int dy);
}

// AreaAttack, for Preview and Hit alike
if (shape.Covers(x - Size / 2, y - Size / 2))
    cells.Add(new Cell(x, y));

// RingArea, the whole change
public bool Covers(int dx, int dy) =>
    Math.Max(Math.Abs(dx), Math.Abs(dy))
        == radius;
```

```mermaid
classDiagram
    class AreaAttack {
        <<closed>>
    }
    class IAreaShape {
        <<interface>>
    }
    class SquareArea {
        <<shape>>
    }
    class CrossArea {
        <<shape>>
    }
    class RingArea {
        <<new shape>>
    }
    AreaAttack ..> IAreaShape : uses
    SquareArea --|> IAreaShape
    CrossArea --|> IAreaShape
    RingArea --|> IAreaShape
```
