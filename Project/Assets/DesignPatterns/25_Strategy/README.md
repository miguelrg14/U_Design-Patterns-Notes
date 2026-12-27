# 25 · Strategy

A veteran tower changes its targeting rule in battle: nearest, weakest or fastest.

**Problem.** When each rule is a subclass of the tower, changing the rule means building another tower. Its kills and veteran bonus go back to zero.

**Solution.** The rule is an object the tower holds and asks. Swapping it at run time changes only the choice of target; kills, damage and range stay where they were.

**When not to use it.** A rule that never changes, or fits in one line, needs no interface: a Func<> is a strategy too. State swaps itself; Template Method replaces steps by inheritance; Bridge splits two hierarchies.

Scene: `25_Strategy.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

One tower subclass per rule.

![Without the pattern](../../../../docs/screenshots/25_Strategy_without.jpg)

```csharp
// An object cannot change its class
naive = new NaiveWeakestTower(x, z, range);

// NaiveWeakestTower
protected override Creep Pick(
    List<Creep> inRange)
    => inRange.OrderBy(c => c.Health)
        .First();
```

```mermaid
classDiagram
    class NaiveTower {
        <<base tower>>
    }
    class NaiveNearestTower {
        <<subclass>>
    }
    class NaiveWeakestTower {
        <<subclass>>
    }
    class NaiveFastestTower {
        <<subclass>>
    }
    NaiveNearestTower --|> NaiveTower
    NaiveWeakestTower --|> NaiveTower
    NaiveFastestTower --|> NaiveTower
```

## With the pattern

One tower; the rule is plugged in.

![With the pattern](../../../../docs/screenshots/25_Strategy_with.jpg)

```csharp
// Tower
Creep target =
    Targeting.Pick(this, inRange);

// WeakestFirst
public Creep Pick(Tower tower,
    IReadOnlyList<Creep> inRange)
    => inRange.OrderBy(creep => creep.Health)
        .FirstOrDefault();

// Changing the rule
tower.Targeting = new WeakestFirst();
```

```mermaid
classDiagram
    class Tower {
        <<context>>
    }
    class ITargeting {
        <<interface>>
    }
    class NearestFirst {
        <<strategy>>
    }
    class WeakestFirst {
        <<strategy>>
    }
    class FastestFirst {
        <<strategy>>
    }
    Tower --> ITargeting : holds
    NearestFirst --|> ITargeting
    WeakestFirst --|> ITargeting
    FastestFirst --|> ITargeting
```
