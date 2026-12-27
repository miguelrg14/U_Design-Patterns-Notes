# 12 · Bridge

Spells have a shape (bolt, nova, wall) and an element (fire, ice, storm).

**Problem.** Two things vary on their own. With one class per combination, three shapes and three elements need nine classes. Four were written, five are missing, and a fourth element adds three more.

**Solution.** Split the two sides. A Spell decides which cells and holds an IElement that decides what happens to each. Six classes cover nine spells. It looks like Strategy, but here both sides are hierarchies that grow apart; Strategy is one context picking one algorithm.

**When not to use it.** If only one dimension changes, plain subclasses or a single interface are enough. The split is also wrong when a shape needs special code for a given element.

Scene: `12_Bridge.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

One class for each combination that someone wrote.

![Without the pattern](../../../../docs/screenshots/12_Bridge_without.jpg)

```csharp
public sealed class NaiveFireBolt
{
    public CastResult Cast(Cell target)
    {
        var effects = new List<CellEffect>();
        foreach (Cell c in Shapes.Line(target))
            effects.Add(
              new CellEffect(c, Effect.Burn));
        return new CastResult(effects);
    }
}
// NaiveIceNova? Not written.
```

```mermaid
classDiagram
    class NaiveFireBolt {
        <<fire + bolt>>
    }
    class NaiveIceBolt {
        <<ice + bolt>>
    }
    class NaiveStormBolt {
        <<storm + bolt>>
    }
    class NaiveFireNova {
        <<fire + nova>>
    }
```

## With the pattern

A shape holds an element; any pair works.

![With the pattern](../../../../docs/screenshots/12_Bridge_with.jpg)

```csharp
// Spell
private readonly IElement element;

foreach (Cell cell in cells)
    effects.Add(element.Touch(cell));

// Nova
public override CastResult Cast(Cell target)
    => Touch(Shapes.Square(target));

// Ice
public CellEffect Touch(Cell cell)
    => new CellEffect(cell, Effect.Freeze);
```

```mermaid
classDiagram
    class Spell {
        <<abstraction>>
    }
    class IElement {
        <<interface>>
    }
    class Bolt {
        <<shape>>
    }
    class Nova {
        <<shape>>
    }
    class WallSpell {
        <<shape>>
    }
    class Fire {
        <<element>>
    }
    class Ice {
        <<element>>
    }
    class Storm {
        <<element>>
    }
    Spell --> IElement : bridge
    Bolt --|> Spell
    Nova --|> Spell
    WallSpell --|> Spell
    Fire --|> IElement
    Ice --|> IElement
    Storm --|> IElement
```
