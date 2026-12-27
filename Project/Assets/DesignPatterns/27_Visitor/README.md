# 27 · Visitor

Run different reports, repair bill and blast damage, over crates and turrets.

**Problem.** Each report asks every item for its type. An armoured turret is also a turret, so the turret branch catches it first and the bill says 120 instead of 200.

**Solution.** Each item calls the visitor method for its own class, so the right one is chosen without type tests. A new report is a new visitor. Every concrete item overrides Accept, even a subclass, or it is billed as its parent.

**When not to use it.** If new item types appear often, every visitor must change. For operations that stay put, a normal virtual method on the item is simpler.

Scene: `27_Visitor.unity` · Code: [Core](Core) · Tests: [Tests](Tests)

## Without the pattern

Each report is a chain of type tests.

![Without the pattern](../../../../docs/screenshots/27_Visitor_without.jpg)

```csharp
if (item is Crate)
    cost = RepairBill.CrateCost;
else if (item is Turret)
    cost = RepairBill.TurretCost;
else if (item is ArmoredTurret)
    // never reached
    cost = RepairBill.ArmoredCost;
```

```mermaid
classDiagram
    class NaiveRepairBill {
        <<type tests>>
    }
    class Crate {
        <<item>>
    }
    class Turret {
        <<item>>
    }
    class ArmoredTurret {
        <<is a Turret>>
    }
    class NaiveBlastReport {
        <<copied tests>>
    }
    NaiveRepairBill ..> Crate : uses
    NaiveRepairBill ..> Turret : uses
    NaiveRepairBill ..> ArmoredTurret : uses
    NaiveBlastReport ..> Crate : uses
    NaiveBlastReport ..> Turret : uses
    NaiveBlastReport ..> ArmoredTurret : uses
```

## With the pattern

The item picks the method; the visitor does the work.

![With the pattern](../../../../docs/screenshots/27_Visitor_with.jpg)

```csharp
// Turret
public virtual void Accept(
    IBaseVisitor visitor)
    => visitor.Visit(this);

// ArmoredTurret
public override void Accept(
    IBaseVisitor visitor)
    => visitor.Visit(this);

// RepairBill
public void Visit(ArmoredTurret turret)
    => Add("armoured turret", ArmoredCost);
```

```mermaid
classDiagram
    class IBaseItem {
        <<interface>>
    }
    class IBaseVisitor {
        <<interface>>
    }
    class Crate {
        <<element>>
    }
    class Turret {
        <<element>>
    }
    class ArmoredTurret {
        <<element>>
    }
    class RepairBill {
        <<visitor>>
    }
    class BlastReport {
        <<visitor>>
    }
    IBaseItem ..> IBaseVisitor : Accept
    Crate --|> IBaseItem
    Turret --|> IBaseItem
    ArmoredTurret --|> Turret
    RepairBill --|> IBaseVisitor
    BlastReport --|> IBaseVisitor
```
