# 22 · Memento

Save the hero before the boss, fight, and load the checkpoint again.

**Problem.** A checkpoint taken from outside can only copy what the hero shows and lets others write. Stamina is not writable from outside, so a restore mixes the old health with the new stamina.

**Solution.** The hero writes its own state into a memento only it can open. The keeper stores mementos and hands them back without seeing inside, so encapsulation stays and nothing is left out.

**When not to use it.** Large states saved very often cost memory: store only the differences, or use Command and undo each action. Command records what was done; Memento records how things were.

Scene: `22_Memento.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

The checkpoint copies public values from outside.

![Without the pattern](../../../../docs/screenshots/22_Memento_without.jpg)

```csharp
public void Save(NaiveHero hero, int slot)
{
    health[slot] = hero.Health;
    position[slot] = hero.Position;
    // Stamina has a private setter
    used[slot] = true;
    last = slot;
}
```

```mermaid
classDiagram
    class NaiveCheckpoint {
        <<copies values>>
    }
    class NaiveHero {
        <<hero>>
    }
    NaiveCheckpoint ..> NaiveHero : uses
```

## With the pattern

The hero saves itself; the keeper only stores.

![With the pattern](../../../../docs/screenshots/22_Memento_with.jpg)

```csharp
// Hero
public IHeroMemento Save()
    => new Memento(this);

// CheckpointKeeper
public void Save(Hero hero, int slot = 0)
{
    slots[slot] = hero.Save();
    last = slot;
}

private sealed class Memento : IHeroMemento
{
    // Health, Position and Stamina
}
```

```mermaid
classDiagram
    class CheckpointKeeper {
        <<caretaker>>
    }
    class Hero {
        <<originator>>
    }
    class IHeroMemento {
        <<interface>>
    }
    Hero ..> IHeroMemento : creates
    CheckpointKeeper --> IHeroMemento : holds
```
