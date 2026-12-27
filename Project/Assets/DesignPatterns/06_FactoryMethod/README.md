# 06 · Factory Method

Three camps send waves of creatures. A camp must never have more than six alive.

**Problem.** Every camp runs the same wave: count, cap, number, place. Only the creature differs. Written as one method per creature, the algorithm exists three times, and the skeleton copy lost the cap.

**Solution.** EnemyCamp writes the wave once and calls CreateEnemy() for the one step that varies. Each camp overrides that method and nothing else, so no camp can forget the cap.

**When not to use it.** If only the class changes and there is no surrounding algorithm, pass a delegate. A static Create(type) helper is a useful simple factory, but it is not this pattern.

Scene: `06_FactoryMethod.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

One spawner, three copies of the wave.

![Without the pattern](../../../../docs/screenshots/06_FactoryMethod_without.jpg)

```csharp
public IReadOnlyList<Enemy> SpawnSkeletons(
    int count)
{
    var wave = new List<Enemy>();
    // Copied from SpawnGoblins, without the cap
    for (int i = 0; i < count; i++)
    {
        var enemy = new Skeleton();
        enemy.Place(++skeletonCount, skeletons.Count);
        skeletons.Add(enemy);
        wave.Add(enemy);
    }
    return wave;
}
```

```mermaid
classDiagram
    class NaiveSpawner {
        <<spawns all>>
    }
    class Goblin {
        <<product>>
    }
    class Skeleton {
        <<product>>
    }
    class Slime {
        <<product>>
    }
    NaiveSpawner ..> Goblin : creates
    NaiveSpawner ..> Skeleton : creates
    NaiveSpawner ..> Slime : creates
```

## With the pattern

The base camp owns the wave; each camp only creates.

![With the pattern](../../../../docs/screenshots/06_FactoryMethod_with.jpg)

```csharp
// EnemyCamp
for (int i = 0; i < count && alive.Count < Cap; i++)
{
    Enemy enemy = CreateEnemy();
    enemy.Place(++spawned, alive.Count);
    alive.Add(enemy);
    wave.Add(enemy);
}

protected abstract Enemy CreateEnemy();

// SkeletonCrypt
protected override Enemy CreateEnemy()
    => new Skeleton();
```

```mermaid
classDiagram
    class EnemyCamp {
        <<creator>>
    }
    class Enemy {
        <<product>>
    }
    class GoblinCamp {
        <<concrete creator>>
    }
    class SkeletonCrypt {
        <<concrete creator>>
    }
    class SlimePit {
        <<concrete creator>>
    }
    class Goblin {
        <<concrete product>>
    }
    class Skeleton {
        <<concrete product>>
    }
    class Slime {
        <<concrete product>>
    }
    GoblinCamp --|> EnemyCamp
    SkeletonCrypt --|> EnemyCamp
    SlimePit --|> EnemyCamp
    Goblin --|> Enemy
    Skeleton --|> Enemy
    Slime --|> Enemy
    GoblinCamp ..> Goblin : creates
    SkeletonCrypt ..> Skeleton : creates
    SlimePit ..> Slime : creates
```
