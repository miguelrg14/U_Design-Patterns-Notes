namespace DesignPatterns.D03_LiskovSubstitution
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class LiskovSubstitutionDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Liskov Substitution",
                Scenario = "A patrol order walks a unit to the end of a 20 m track.",
                Problem = "The base class promises that Advance moves the unit. The turret overrides it to do nothing. " +
                    "The patrol believes the promise and loops until a safety limit stops it.",
                Solution = "Only units that can keep the promise implement IMovable, and its contract is written down. " +
                    "The turret is still a Unit, but it cannot be handed to the patrol, so the error moves to compile time.",
                WhenNot = "This is not a ban on overriding. An override is fine when callers cannot be surprised by it: " +
                    "it keeps what the base type promised.",
                Without = new ModeInfo
                {
                    Summary = "Every unit claims to walk; one of them does not.",
                    Code =
@"// NaiveTurret : NaiveWalker
public override void Advance(float metres)
    { }

// NaivePatrol
while (unit.Position < goal
    && steps < SafetyLimit)
{
    unit.Advance(Patrol.StepLength);
    steps++;
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaivePatrol), "client", 1, 0)
                        .Box(nameof(NaiveWalker), "base class", 1, 1)
                        .Box(nameof(NaiveScout), "walks", 0, 2)
                        .Box(nameof(NaiveWagon), "walks", 1, 2)
                        .Box(nameof(NaiveTurret), "does not walk", 2, 2)
                        .Link(nameof(NaivePatrol), nameof(NaiveWalker), LinkKind.Uses)
                        .Link(nameof(NaiveScout), nameof(NaiveWalker), LinkKind.Implements)
                        .Link(nameof(NaiveWagon), nameof(NaiveWalker), LinkKind.Implements)
                        .Link(nameof(NaiveTurret), nameof(NaiveWalker), LinkKind.Implements)
                },
                With = new ModeInfo
                {
                    Summary = "Only what can move is movable.",
                    Code =
@"public interface IMovable
{
    float Position { get; }
    void Advance(float metres);
}

public sealed class Scout : Unit, IMovable
public sealed class Turret : Unit

// Patrol
while (unit.Position < goal)
{
    unit.Advance(StepLength);
    steps++;
}",
                    Diagram = new Diagram()
                        .Box(nameof(Patrol), "client", 1, 0)
                        .Box(nameof(IMovable), "interface", 1, 1)
                        .Box(nameof(Unit), "base class", 2, 1)
                        .Box(nameof(Scout), "movable unit", 0, 2)
                        .Box(nameof(Wagon), "movable unit", 1, 2)
                        .Box(nameof(Turret), "unit only", 2, 2)
                        .Link(nameof(Patrol), nameof(IMovable), LinkKind.Uses)
                        .Link(nameof(Scout), nameof(IMovable), LinkKind.Implements)
                        .Link(nameof(Wagon), nameof(IMovable), LinkKind.Implements)
                        .Link(nameof(Turret), nameof(Unit), LinkKind.Implements)
                }
            };
        }
    }
}
