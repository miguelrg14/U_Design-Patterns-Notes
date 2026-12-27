# 04 · Interface Segregation

Cast open, ignite or break on a room with a chest, a torch, a door and a statue.

**Problem.** One prop interface holds every spell, so each prop must implement all three. Five of the twelve methods can only throw, and the caller finds out by trying.

**Solution.** One small interface per thing a caller can ask for. A prop implements only what it can do, and the caster skips the rest without calling it.

**When not to use it.** Do not make one interface per method by reflex. Split where callers need different things; methods that are always used together belong together.

Scene: `04_InterfaceSegregation.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the principle

One wide interface, with stubs that throw.

![Without the principle](../../../../docs/screenshots/04_InterfaceSegregation_without.jpg)

```csharp
public interface INaiveProp
{
    void Open();
    void Ignite();
    void Break();
}

// NaiveStatue
public void Ignite() =>
    throw new NotSupportedException();

// NaiveSpellCaster
try { spell(prop); }
catch (NotSupportedException) { }
```

```mermaid
classDiagram
    class NaiveSpellCaster {
        <<client>>
    }
    class INaiveProp {
        <<interface>>
    }
    class NaiveChest {
        <<1 stub>>
    }
    class NaiveTorch {
        <<2 stubs>>
    }
    class NaiveDoor {
        <<0 stubs>>
    }
    class NaiveStatue {
        <<2 stubs>>
    }
    NaiveSpellCaster ..> INaiveProp : uses
    NaiveChest --|> INaiveProp
    NaiveTorch --|> INaiveProp
    NaiveDoor --|> INaiveProp
    NaiveStatue --|> INaiveProp
```

## With the principle

Three narrow interfaces; no stubs.

![With the principle](../../../../docs/screenshots/04_InterfaceSegregation_with.jpg)

```csharp
public sealed class Torch : IIgnitable
{
    public bool IsLit { get; private set; }

    public void Ignite() => IsLit = true;
}

// SpellCaster
foreach (object prop in props)
{
    if (!(prop is T target)) continue;
    spell(target);
    report.Succeeded(prop);
}
```

```mermaid
classDiagram
    class SpellCaster {
        <<client>>
    }
    class IOpenable {
        <<interface>>
    }
    class IIgnitable {
        <<interface>>
    }
    class IBreakable {
        <<interface>>
    }
    class Chest {
        <<open, break>>
    }
    class Torch {
        <<ignite>>
    }
    class WoodenDoor {
        <<all three>>
    }
    class Statue {
        <<break>>
    }
    SpellCaster ..> IOpenable : uses
    SpellCaster ..> IIgnitable : uses
    SpellCaster ..> IBreakable : uses
    Chest --|> IOpenable
    Chest --|> IBreakable
    Torch --|> IIgnitable
    WoodenDoor --|> IOpenable
    WoodenDoor --|> IIgnitable
    WoodenDoor --|> IBreakable
    Statue --|> IBreakable
```
