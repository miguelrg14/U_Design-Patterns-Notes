namespace DesignPatterns.D12_Bridge
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class BridgeDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Bridge",
                Scenario = "Spells have a shape (bolt, nova, wall) and an element (fire, ice, storm).",
                Problem = "Two things vary on their own. With one class per combination, three shapes and three " +
                    "elements need nine classes. Four were written, five are missing, and a fourth element adds three more.",
                Solution = "Split the two sides. A Spell decides which cells and holds an IElement that decides what " +
                    "happens to each. Six classes cover nine spells. It looks like Strategy, but here both sides are " +
                    "hierarchies that grow apart; Strategy is one context picking one algorithm.",
                WhenNot = "If only one dimension changes, plain subclasses or a single interface are enough. " +
                    "The split is also wrong when a shape needs special code for a given element.",
                Without = new ModeInfo
                {
                    Summary = "One class for each combination that someone wrote.",
                    Code =
@"public sealed class NaiveFireBolt
{
    public CastResult Cast(Cell target)
    {
        var effects = new List<CellEffect>();
        foreach (Cell c in Shapes.Line(target))
            effects.Add(
              new CellEffect(c, Effect.Burn));
        return new CastResult(effects);
    }
}
// NaiveIceNova? Not written.",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveFireBolt), "fire + bolt", 0, 0)
                        .Box(nameof(NaiveIceBolt), "ice + bolt", 1, 0)
                        .Box(nameof(NaiveStormBolt), "storm + bolt", 2, 0)
                        .Box(nameof(NaiveFireNova), "fire + nova", 0, 1)
                },
                With = new ModeInfo
                {
                    Summary = "A shape holds an element; any pair works.",
                    Code =
@"// Spell
private readonly IElement element;

foreach (Cell cell in cells)
    effects.Add(element.Touch(cell));

// Nova
public override CastResult Cast(Cell target)
    => Touch(Shapes.Square(target));

// Ice
public CellEffect Touch(Cell cell)
    => new CellEffect(cell, Effect.Freeze);",
                    Diagram = new Diagram()
                        .Box(nameof(Spell), "abstraction", 0, 0)
                        .Box(nameof(IElement), "interface", 2, 0)
                        .Box(nameof(Bolt), "shape", 0, 1)
                        .Box(nameof(Nova), "shape", 0, 2)
                        .Box(nameof(WallSpell), "shape", 0, 3)
                        .Box(nameof(Fire), "element", 2, 1)
                        .Box(nameof(Ice), "element", 2, 2)
                        .Box(nameof(Storm), "element", 2, 3)
                        .Link(nameof(Spell), nameof(IElement), LinkKind.Holds, "bridge")
                        .Link(nameof(Bolt), nameof(Spell), LinkKind.Implements)
                        .Link(nameof(Nova), nameof(Spell), LinkKind.Implements)
                        .Link(nameof(WallSpell), nameof(Spell), LinkKind.Implements)
                        .Link(nameof(Fire), nameof(IElement), LinkKind.Implements)
                        .Link(nameof(Ice), nameof(IElement), LinkKind.Implements)
                        .Link(nameof(Storm), nameof(IElement), LinkKind.Implements)
                }
            };
        }
    }
}
