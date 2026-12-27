# 16 · Flyweight

Plant thousands of trees of three species.

**Problem.** Every tree carries its own copy of the species outline, 1 KB each. Two thousand trees hold about 2000 KB of data that only has three different values.

**Solution.** TreeSpecies keeps what a species shares and never changes. SpeciesCatalog hands out one object per name. PlantedTree keeps only what differs: position, scale and a reference.

**When not to use it.** Not for a few objects, or for state that differs in each one. The gain here is memory only: both forests are drawn the same way.

Scene: `16_Flyweight.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Each tree builds and keeps its own outline.

![Without the pattern](../../../../docs/screenshots/16_Flyweight_without.jpg)

```csharp
public sealed class NaiveTree
{
    public readonly string Name;
    public readonly int ColourCode;
    public readonly float[] Outline;
    public readonly float X, Z, Scale;

    // constructor, once per tree
    Outline = Outlines.Build(name);
}
```

```mermaid
classDiagram
    class NaiveForest {
        <<owner>>
    }
    class NaiveTree {
        <<all its data>>
    }
    NaiveForest --> NaiveTree : holds
```

## With the pattern

Trees of a species point at one shared object.

![With the pattern](../../../../docs/screenshots/16_Flyweight_with.jpg)

```csharp
// SpeciesCatalog
public TreeSpecies Get(string name)
{
    if (!species.TryGetValue(name,
        out TreeSpecies found))
        species[name] = found =
        new TreeSpecies(name, ColourOf(name));
    return found;
}

// PlantedTree
public readonly float X, Z, Scale;
public readonly TreeSpecies Species;
```

```mermaid
classDiagram
    class Forest {
        <<client>>
    }
    class SpeciesCatalog {
        <<factory>>
    }
    class PlantedTree {
        <<extrinsic state>>
    }
    class TreeSpecies {
        <<flyweight>>
    }
    Forest --> PlantedTree : holds
    SpeciesCatalog ..> TreeSpecies : creates
    PlantedTree --> TreeSpecies : holds
```
