namespace DesignPatterns.D20_Iterator
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class IteratorDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Iterator",
                Scenario = "Two scouts explore the same nine rooms at the same time, each in its own order.",
                Problem = "The map keeps the position of the walk inside itself. Two scouts move the same cursor, " +
                    "so each one only sees the rooms the other did not take.",
                Solution = "Every walk is an object with its own position and visited set. The map hands out as many " +
                    "as asked, in either order, and keeps its rooms private. The walks are written by hand here " +
                    "to be seen; yield return makes the compiler write such classes.",
                WhenNot = "For a plain list, foreach already is this pattern. Do not write an enumerator " +
                    "when yield return or the collection you have does the job.",
                Without = new ModeInfo
                {
                    Summary = "One cursor inside the map, shared by both scouts.",
                    Code =
@"public sealed class NaiveDungeonMap
{
    private readonly List<Room> order;
    private int cursor;

    public Room Next() =>
        cursor < order.Count
            ? order[cursor++]
            : null;
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveDungeonMap), "map and cursor", 1, 0)
                        .Box(nameof(Room), "element", 1, 1)
                        .Link(nameof(NaiveDungeonMap), nameof(Room), LinkKind.Holds)
                },
                With = new ModeInfo
                {
                    Summary = "Each scout gets its own walk over the same map.",
                    Code =
@"// NearestFirstWalk : IEnumerator<Room>
public bool MoveNext()
{
    if (pending.Count == 0) return false;
    Current = pending.Dequeue();
    foreach (Room exit
        in exits[Current.Index])
        if (visited.Add(exit))
            pending.Enqueue(exit);
    return true;
}

// DungeonMap
public IEnumerable<Room> NearestFirst()",
                    Diagram = new Diagram()
                        .Box(nameof(DungeonMap), "aggregate", 1, 0)
                        .Box(nameof(NearestFirstWalk), "iterator", 0, 1)
                        .Box(nameof(DeepestFirstWalk), "iterator", 2, 1)
                        .Box(nameof(Room), "element", 1, 2)
                        .Link(nameof(DungeonMap), nameof(NearestFirstWalk), LinkKind.Creates)
                        .Link(nameof(DungeonMap), nameof(DeepestFirstWalk), LinkKind.Creates)
                        .Link(nameof(DungeonMap), nameof(Room), LinkKind.Holds)
                        .Link(nameof(NearestFirstWalk), nameof(Room), LinkKind.Uses)
                        .Link(nameof(DeepestFirstWalk), nameof(Room), LinkKind.Uses)
                }
            };
        }
    }
}
