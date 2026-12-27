namespace DesignPatterns.D13_Composite
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class CompositeDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Composite",
                Scenario = "Order a soldier, a squad or the whole army to advance. Squads can contain squads.",
                Problem = "The army keeps soldiers and squads apart and writes one loop per level. " +
                    "A squad inside a squad is deeper than the loops, so the medics stay behind.",
                Solution = "Soldier and Squad share IArmyNode. A squad passes the order to its members without " +
                    "asking what they are, so any depth works and the caller treats one soldier like an army.",
                WhenNot = "A flat list needs no tree. Neither does a tree where leaves and groups have no " +
                    "operation in common: the shared interface would be full of methods that do nothing.",
                Without = new ModeInfo
                {
                    Summary = "Two lists and a loop for each of two levels.",
                    Code =
@"// NaiveArmy
public void Advance(float metres)
{
    foreach (Soldier soldier in Soldiers)
        soldier.Advance(metres);
    foreach (NaiveSquad squad in Squads)
        AdvanceSquad(squad, metres);
}

public void AdvanceSquad(
    NaiveSquad squad, float metres)
{
    foreach (Soldier s in squad.Soldiers)
        s.Advance(metres);
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveArmy), "loops by level", 1, 0)
                        .Box(nameof(NaiveSquad), "group", 0, 1)
                        .Box(nameof(Soldier), "unit", 2, 1)
                        .Link(nameof(NaiveArmy), nameof(NaiveSquad), LinkKind.Holds)
                        .Link(nameof(NaiveArmy), nameof(Soldier), LinkKind.Holds)
                        .Link(nameof(NaiveSquad), nameof(Soldier), LinkKind.Holds)
                },
                With = new ModeInfo
                {
                    Summary = "One interface for a soldier and for any group.",
                    Code =
@"public interface IArmyNode
{
    int Count { get; }
    void Advance(float metres);
}

// Squad
private readonly List<IArmyNode> members;

public void Advance(float metres)
{
    foreach (IArmyNode member in members)
        member.Advance(metres);
}",
                    Diagram = new Diagram()
                        .Box(nameof(IArmyNode), "interface", 1, 0)
                        .Box(nameof(Soldier), "leaf", 0, 1)
                        .Box(nameof(Squad), "composite", 2, 1)
                        .Link(nameof(Soldier), nameof(IArmyNode), LinkKind.Implements)
                        .Link(nameof(Squad), nameof(IArmyNode), LinkKind.Implements)
                        .Link(nameof(Squad), nameof(IArmyNode), LinkKind.Holds)
                }
            };
        }
    }
}
