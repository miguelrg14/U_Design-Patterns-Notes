namespace DesignPatterns.D25_Strategy
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class StrategyDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Strategy",
                Scenario = "A veteran tower changes its targeting rule in battle: nearest, weakest or fastest.",
                Problem = "When each rule is a subclass of the tower, changing the rule means building another tower. " +
                    "Its kills and veteran bonus go back to zero.",
                Solution = "The rule is an object the tower holds and asks. Swapping it at run time changes only the " +
                    "choice of target; kills, damage and range stay where they were.",
                WhenNot = "A rule that never changes, or fits in one line, needs no interface: a Func<> is a strategy " +
                    "too. State swaps itself; Template Method replaces steps by inheritance; Bridge splits two " +
                    "hierarchies.",
                Without = new ModeInfo
                {
                    Summary = "One tower subclass per rule.",
                    Code =
@"// An object cannot change its class
naive = new NaiveWeakestTower(x, z, range);

// NaiveWeakestTower
protected override Creep Pick(
    List<Creep> inRange)
    => inRange.OrderBy(c => c.Health)
        .First();",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveTower), "base tower", 1, 0)
                        .Box(nameof(NaiveNearestTower), "subclass", 0, 2)
                        .Box(nameof(NaiveWeakestTower), "subclass", 1, 2)
                        .Box(nameof(NaiveFastestTower), "subclass", 2, 2)
                        .Link(nameof(NaiveNearestTower), nameof(NaiveTower), LinkKind.Implements)
                        .Link(nameof(NaiveWeakestTower), nameof(NaiveTower), LinkKind.Implements)
                        .Link(nameof(NaiveFastestTower), nameof(NaiveTower), LinkKind.Implements)
                },
                With = new ModeInfo
                {
                    Summary = "One tower; the rule is plugged in.",
                    Code =
@"// Tower
Creep target =
    Targeting.Pick(this, inRange);

// WeakestFirst
public Creep Pick(Tower tower,
    IReadOnlyList<Creep> inRange)
    => inRange.OrderBy(creep => creep.Health)
        .FirstOrDefault();

// Changing the rule
tower.Targeting = new WeakestFirst();",
                    Diagram = new Diagram()
                        .Box(nameof(Tower), "context", 1, 0)
                        .Box(nameof(ITargeting), "interface", 1, 1)
                        .Box(nameof(NearestFirst), "strategy", 0, 2)
                        .Box(nameof(WeakestFirst), "strategy", 1, 2)
                        .Box(nameof(FastestFirst), "strategy", 2, 2)
                        .Link(nameof(Tower), nameof(ITargeting), LinkKind.Holds)
                        .Link(nameof(NearestFirst), nameof(ITargeting), LinkKind.Implements)
                        .Link(nameof(WeakestFirst), nameof(ITargeting), LinkKind.Implements)
                        .Link(nameof(FastestFirst), nameof(ITargeting), LinkKind.Implements)
                }
            };
        }
    }
}
