namespace DesignPatterns.D14_Decorator
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class DecoratorDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Decorator",
                Scenario = "Stack enchantments on a sword and hit a dummy. Order matters and one can be added twice.",
                Problem = "With a flag per enchantment inside the sword, a second Sharpen is lost and the order is " +
                    "written once in Strike. Sharpen then Double cannot differ from Double then Sharpen.",
                Solution = "Each enchantment is an IAttack that wraps another one and changes its result. The caller " +
                    "builds the stack, so order and repetition are data. A Proxy also wraps, but it usually manages " +
                    "its subject itself and is not stacked to add effects.",
                WhenNot = "For plain stat sums a list of modifiers is simpler and easier to inspect. " +
                    "Deep stacks are also hard to debug and to remove a middle layer from.",
                Without = new ModeInfo
                {
                    Summary = "One sword, one flag per enchantment, a fixed order.",
                    Code =
@"public bool Sharpened, Burning, Doubled;

// Strike
int damage = Sword.Damage;
report.Add(nameof(NaiveSword), damage);
if (Sharpened)
  report.Add(nameof(Sharpened), damage += 5);
if (Burning)
  report.Add(nameof(Burning), damage += 4);
if (Doubled)
  report.Add(nameof(Doubled), damage *= 2);
return report;",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveSword), "all the flags", 1, 0)
                },
                With = new ModeInfo
                {
                    Summary = "Every enchantment wraps the attack below it.",
                    Code =
@"// Enchantment : IAttack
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
    new Sharpen(new Sword()));",
                    Diagram = new Diagram()
                        .Box(nameof(IAttack), "interface", 1, 0)
                        .Box(nameof(Sword), "component", 0, 1)
                        .Box(nameof(Enchantment), "decorator", 2, 1)
                        .Box(nameof(Sharpen), "+5", 0, 2)
                        .Box(nameof(FireEdge), "+4", 1, 2)
                        .Box(nameof(DoubleStrike), "x2", 2, 2)
                        .Link(nameof(Sword), nameof(IAttack), LinkKind.Implements)
                        .Link(nameof(Enchantment), nameof(IAttack), LinkKind.Implements)
                        .Link(nameof(Enchantment), nameof(IAttack), LinkKind.Holds)
                        .Link(nameof(Sharpen), nameof(Enchantment), LinkKind.Implements)
                        .Link(nameof(FireEdge), nameof(Enchantment), LinkKind.Implements)
                        .Link(nameof(DoubleStrike), nameof(Enchantment), LinkKind.Implements)
                }
            };
        }
    }
}
