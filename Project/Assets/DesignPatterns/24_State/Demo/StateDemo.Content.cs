namespace DesignPatterns.D24_State
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class StateDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "State",
                Scenario = "A guard patrols, chases the thief on sight, searches when he is lost, then goes back.",
                Problem = "One flag per behaviour allows combinations that mean nothing. Seeing the thief again " +
                    "during a search leaves chasing and searching both on, and the guard is pulled two ways.",
                Solution = "Each behaviour is a class that decides the next one. The guard holds exactly one state, " +
                    "so two at once cannot happen. The states change the guard; the client never picks one.",
                WhenNot = "With two states and one transition, a bool or an enum is clearer. Strategy has the same " +
                    "shape, but there the client chooses, and strategies do not know each other.",
                Without = new ModeInfo
                {
                    Summary = "Three booleans, updated by hand.",
                    Code =
@"if (seesThief)
{
    IsPatrolling = false;
    IsChasing = true;
    // IsSearching is never cleared here
}
else if (IsChasing)
{
    IsChasing = false;
    IsSearching = true;
    searchLeft = Searching.Seconds;
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveGuard), "three flags", 1, 0)
                },
                With = new ModeInfo
                {
                    Summary = "One state object at a time; it picks the next.",
                    Code =
@"// Guard
public void Tick(float dt, bool seesThief)
    => State.Tick(this, dt, seesThief);

// Searching
left -= dt;
if (seesThief)
    guard.ChangeState(new Chasing());
else if (left <= 0f)
    guard.ChangeState(new Patrolling());",
                    Diagram = new Diagram()
                        .Box(nameof(Guard), "context", 1, 0)
                        .Box(nameof(GuardState), "state", 1, 1)
                        .Box(nameof(Patrolling), "concrete state", 0, 2)
                        .Box(nameof(Chasing), "concrete state", 1, 2)
                        .Box(nameof(Searching), "concrete state", 2, 2)
                        .Link(nameof(Guard), nameof(GuardState), LinkKind.Holds)
                        .Link(nameof(Patrolling), nameof(GuardState), LinkKind.Implements)
                        .Link(nameof(Chasing), nameof(GuardState), LinkKind.Implements)
                        .Link(nameof(Searching), nameof(GuardState), LinkKind.Implements)
                }
            };
        }
    }
}
