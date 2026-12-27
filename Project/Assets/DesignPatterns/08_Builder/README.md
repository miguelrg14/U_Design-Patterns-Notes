# 08 · Builder

A shipyard builds a ship part by part, and writes its parts list with the same steps.

**Problem.** A constructor with four ints accepts them in any order. A swapped call compiles, the scout ships with 1 engine and 3 guns, and a ship with no engine is accepted too.

**Solution.** Named steps say what each number is, and Build() checks the result. The Shipyard director keeps each recipe in one place and can feed any builder, so one recipe yields a ship or its parts list.

**When not to use it.** For objects with two or three values. Named arguments and object initialisers solve many long constructors in C#.

Scene: `08_Builder.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

One constructor, four numbers, no check.

![Without the pattern](../../../../docs/screenshots/08_Builder_without.jpg)

```csharp
public NaiveShip(int hull, int engines,
    int guns, int cargo)
{
    Hull = hull;
    Engines = engines;
    Guns = guns;
    Cargo = cargo;
}

// Wanted: 3 engines, 1 gun
var ship = new NaiveShip(1, 1, 3, 0);
```

```mermaid
classDiagram
    class NaiveShip {
        <<product>>
    }
```

## With the pattern

A director runs named steps on any builder.

![With the pattern](../../../../docs/screenshots/08_Builder_with.jpg)

```csharp
public void ConstructScout(
    IShipBuilder builder)
{
    builder.Reset();
    builder.AddHull(1);
    builder.AddEngines(3);
    builder.AddGuns(1);
}

// ShipBuilder.Build()
if (engines <= 0)
    throw new InvalidOperationException(
        "A ship needs an engine.");
```

```mermaid
classDiagram
    class Shipyard {
        <<director>>
    }
    class IShipBuilder {
        <<interface>>
    }
    class ShipBuilder {
        <<builder>>
    }
    class PartsListBuilder {
        <<builder>>
    }
    class Ship {
        <<product>>
    }
    class PartsList {
        <<product>>
    }
    Shipyard ..> IShipBuilder : uses
    ShipBuilder --|> IShipBuilder
    PartsListBuilder --|> IShipBuilder
    ShipBuilder ..> Ship : creates
    PartsListBuilder ..> PartsList : creates
```
