namespace DesignPatterns.D27_Visitor
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class VisitorDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Visitor",
                Scenario = "Run different reports, repair bill and blast damage, over crates and turrets.",
                Problem = "Each report asks every item for its type. An armoured turret is also a turret, so the " +
                    "turret branch catches it first and the bill says 120 instead of 200.",
                Solution = "Each item calls the visitor method for its own class, so the right one is chosen without " +
                    "type tests. A new report is a new visitor. Every concrete item overrides Accept, " +
                    "even a subclass, or it is billed as its parent.",
                WhenNot = "If new item types appear often, every visitor must change. For operations that stay put, " +
                    "a normal virtual method on the item is simpler.",
                Without = new ModeInfo
                {
                    Summary = "Each report is a chain of type tests.",
                    Code =
@"if (item is Crate)
    cost = RepairBill.CrateCost;
else if (item is Turret)
    cost = RepairBill.TurretCost;
else if (item is ArmoredTurret)
    // never reached
    cost = RepairBill.ArmoredCost;",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveRepairBill), "type tests", 1, 0)
                        .Box(nameof(Crate), "item", 0, 1)
                        .Box(nameof(Turret), "item", 1, 1)
                        .Box(nameof(ArmoredTurret), "is a Turret", 2, 1)
                        .Box(nameof(NaiveBlastReport), "copied tests", 1, 2)
                        .Link(nameof(NaiveRepairBill), nameof(Crate), LinkKind.Uses)
                        .Link(nameof(NaiveRepairBill), nameof(Turret), LinkKind.Uses)
                        .Link(nameof(NaiveRepairBill), nameof(ArmoredTurret), LinkKind.Uses)
                        .Link(nameof(NaiveBlastReport), nameof(Crate), LinkKind.Uses)
                        .Link(nameof(NaiveBlastReport), nameof(Turret), LinkKind.Uses)
                        .Link(nameof(NaiveBlastReport), nameof(ArmoredTurret), LinkKind.Uses)
                },
                With = new ModeInfo
                {
                    Summary = "The item picks the method; the visitor does the work.",
                    Code =
@"// Turret
public virtual void Accept(
    IBaseVisitor visitor)
    => visitor.Visit(this);

// ArmoredTurret
public override void Accept(
    IBaseVisitor visitor)
    => visitor.Visit(this);

// RepairBill
public void Visit(ArmoredTurret turret)
    => Add(""armoured turret"", ArmoredCost);",
                    Diagram = new Diagram()
                        .Box(nameof(IBaseItem), "interface", 0, 0)
                        .Box(nameof(IBaseVisitor), "interface", 2, 0)
                        .Box(nameof(Crate), "element", 0, 1)
                        .Box(nameof(Turret), "element", 0, 2)
                        .Box(nameof(ArmoredTurret), "element", 0, 3)
                        .Box(nameof(RepairBill), "visitor", 2, 1)
                        .Box(nameof(BlastReport), "visitor", 2, 2)
                        .Link(nameof(IBaseItem), nameof(IBaseVisitor), LinkKind.Uses, "Accept")
                        .Link(nameof(Crate), nameof(IBaseItem), LinkKind.Implements)
                        .Link(nameof(Turret), nameof(IBaseItem), LinkKind.Implements)
                        .Link(nameof(ArmoredTurret), nameof(Turret), LinkKind.Implements)
                        .Link(nameof(RepairBill), nameof(IBaseVisitor), LinkKind.Implements)
                        .Link(nameof(BlastReport), nameof(IBaseVisitor), LinkKind.Implements)
                }
            };
        }
    }
}
