# 14 · Decorator

Stack enchantments on a sword and hit a dummy. Order matters and one can be added twice.

**Problem.** With a flag per enchantment inside the sword, a second Sharpen is lost and the order is written once in Strike. Sharpen then Double cannot differ from Double then Sharpen.

**Solution.** Each enchantment is an IAttack that wraps another one and changes its result. The caller builds the stack, so order and repetition are data. A Proxy also wraps, but it usually manages its subject itself and is not stacked to add effects.

**When not to use it.** For plain stat sums a list of modifiers is simpler and easier to inspect. Deep stacks are also hard to debug and to remove a middle layer from.

Scene: `14_Decorator.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

One sword, one flag per enchantment, a fixed order.

![Without the pattern](../../../../docs/screenshots/14_Decorator_without.jpg)

```csharp
public bool Sharpened, Burning, Doubled;

// Strike
int damage = Sword.Damage;
report.Add(nameof(NaiveSword), damage);
if (Sharpened)
  report.Add(nameof(Sharpened), damage += 5);
if (Burning)
  report.Add(nameof(Burning), damage += 4);
if (Doubled)
  report.Add(nameof(Doubled), damage *= 2);
return report;
```

```mermaid
classDiagram
    class NaiveSword {
        <<all the flags>>
    }
```

## With the pattern

Every enchantment wraps the attack below it.

![With the pattern](../../../../docs/screenshots/14_Decorator_with.jpg)

```csharp
// Enchantment : IAttack
public DamageReport Strike()
{
    DamageReport report = Inner.Strike();
    report.Add(GetType().Name,
        Apply(report.Total));
    return report;
}

// Sharpen
protected override int Apply(int damage)
    => damage + 5;

attack = new Sharpen(
    new Sharpen(new Sword()));
```

```mermaid
classDiagram
    class IAttack {
        <<interface>>
    }
    class Sword {
        <<component>>
    }
    class Enchantment {
        <<decorator>>
    }
    class Sharpen {
        <<+5>>
    }
    class FireEdge {
        <<+4>>
    }
    class DoubleStrike {
        <<x2>>
    }
    Sword --|> IAttack
    Enchantment --|> IAttack
    Enchantment --> IAttack : holds
    Sharpen --|> Enchantment
    FireEdge --|> Enchantment
    DoubleStrike --|> Enchantment
```
