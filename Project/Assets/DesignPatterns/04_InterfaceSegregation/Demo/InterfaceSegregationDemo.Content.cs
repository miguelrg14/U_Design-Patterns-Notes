namespace DesignPatterns.D04_InterfaceSegregation
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class InterfaceSegregationDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Interface Segregation",
                Scenario = "Cast open, ignite or break on a room with a chest, a torch, a door and a statue.",
                Problem = "One prop interface holds every spell, so each prop must implement all three. " +
                    "Five of the twelve methods can only throw, and the caller finds out by trying.",
                Solution = "One small interface per thing a caller can ask for. A prop implements only what it can do, " +
                    "and the caster skips the rest without calling it.",
                WhenNot = "Do not make one interface per method by reflex. Split where callers need different things; " +
                    "methods that are always used together belong together.",
                Without = new ModeInfo
                {
                    Summary = "One wide interface, with stubs that throw.",
                    Code =
@"public interface INaiveProp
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
catch (NotSupportedException) { }",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveSpellCaster), "client", 1, 0)
                        .Box(nameof(INaiveProp), "interface", 1, 1)
                        .Box(nameof(NaiveChest), "1 stub", 0, 2)
                        .Box(nameof(NaiveTorch), "2 stubs", 2, 2)
                        .Box(nameof(NaiveDoor), "0 stubs", 0, 3)
                        .Box(nameof(NaiveStatue), "2 stubs", 2, 3)
                        .Link(nameof(NaiveSpellCaster), nameof(INaiveProp), LinkKind.Uses)
                        .Link(nameof(NaiveChest), nameof(INaiveProp), LinkKind.Implements)
                        .Link(nameof(NaiveTorch), nameof(INaiveProp), LinkKind.Implements)
                        .Link(nameof(NaiveDoor), nameof(INaiveProp), LinkKind.Implements)
                        .Link(nameof(NaiveStatue), nameof(INaiveProp), LinkKind.Implements)
                },
                With = new ModeInfo
                {
                    Summary = "Three narrow interfaces; no stubs.",
                    Code =
@"public sealed class Torch : IIgnitable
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
}",
                    Diagram = new Diagram()
                        .Box(nameof(SpellCaster), "client", 1, 0)
                        .Box(nameof(IOpenable), "interface", 0, 1)
                        .Box(nameof(IIgnitable), "interface", 1, 1)
                        .Box(nameof(IBreakable), "interface", 2, 1)
                        .Box(nameof(Chest), "open, break", 0, 2)
                        .Box(nameof(Torch), "ignite", 1, 2)
                        .Box(nameof(WoodenDoor), "all three", 2, 2)
                        .Box(nameof(Statue), "break", 2, 3)
                        .Link(nameof(SpellCaster), nameof(IOpenable), LinkKind.Uses)
                        .Link(nameof(SpellCaster), nameof(IIgnitable), LinkKind.Uses)
                        .Link(nameof(SpellCaster), nameof(IBreakable), LinkKind.Uses)
                        .Link(nameof(Chest), nameof(IOpenable), LinkKind.Implements)
                        .Link(nameof(Chest), nameof(IBreakable), LinkKind.Implements)
                        .Link(nameof(Torch), nameof(IIgnitable), LinkKind.Implements)
                        .Link(nameof(WoodenDoor), nameof(IOpenable), LinkKind.Implements)
                        .Link(nameof(WoodenDoor), nameof(IIgnitable), LinkKind.Implements)
                        .Link(nameof(WoodenDoor), nameof(IBreakable), LinkKind.Implements)
                        .Link(nameof(Statue), nameof(IBreakable), LinkKind.Implements)
                }
            };
        }
    }
}
