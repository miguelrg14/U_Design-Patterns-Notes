# 09 · Prototype

Hit a slime and it splits into a copy that keeps its current state.

**Problem.** Copying from outside names a concrete class and reads only public members. The fire slime comes back plain, rage is lost, and both slimes share one list of effects.

**Solution.** Each slime implements Clone() through a protected copy constructor. It can reach its private fields, makes its own list, and a subclass returns its own type. The return type stays Slime, because covariant returns do not compile here.

**When not to use it.** For objects that are cheap to build from data: a constructor or a definition asset is simpler.

Scene: `09_Prototype.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

A splitter rebuilds the slime from outside.

![Without the pattern](../../../../docs/screenshots/09_Prototype_without.jpg)

```csharp
public NaiveSlime Copy(NaiveSlime slime)
{
    return new NaiveSlime
    {
        Size = slime.Size,
        Effects = slime.Effects
    };
}
```

```mermaid
classDiagram
    class NaiveSplitter {
        <<copier>>
    }
    class NaiveSlime {
        <<data>>
    }
    class NaiveFireSlime {
        <<subclass>>
    }
    NaiveSplitter ..> NaiveSlime : creates
    NaiveSplitter ..> NaiveFireSlime : uses
    NaiveFireSlime --|> NaiveSlime
```

## With the pattern

The slime copies itself; the shelf hands out clones.

![With the pattern](../../../../docs/screenshots/09_Prototype_with.jpg)

```csharp
protected Slime(Slime source)
{
    Size = source.Size;
    rage = source.rage;
    effects =
        new List<string>(source.effects);
}

public virtual Slime Clone()
    => new Slime(this);

// FireSlime
public override Slime Clone()
    => new FireSlime(this);
```

```mermaid
classDiagram
    class SlimeShelf {
        <<registry>>
    }
    class Slime {
        <<prototype>>
    }
    class FireSlime {
        <<prototype>>
    }
    SlimeShelf --> Slime : holds
    FireSlime --|> Slime
```
