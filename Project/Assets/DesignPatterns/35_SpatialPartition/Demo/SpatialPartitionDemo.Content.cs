namespace DesignPatterns.D35_SpatialPartition
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class SpatialPartitionDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Spatial Partition",
                Scenario = "Each firefly lights up when another is close. Lines show who the pink one is compared with.",
                Problem = "Comparing every pair grows with the square of the number: 600 fireflies are 179,700 " +
                    "checks per pass, and twice as many fireflies are about four times as many checks.",
                Solution = "Put each one in a grid cell as large as the radius. A close one can only be in the " +
                    "same cell or a neighbouring one, so only those 9 cells are checked. The result is the same.",
                WhenNot = "For few objects, or objects of very different sizes. If almost all are in one cell it is " +
                    "the naive search again, and objects that move must be filed again. Quadtree, octree and BVH " +
                    "are the same idea with cells that adapt. Unity's physics queries, such as " +
                    "Physics.OverlapSphere, already do it.",
                Without = new ModeInfo
                {
                    Summary = "Every pair is checked. At 1200, only 10 times a second.",
                    Code =
@"// NaiveSearch.Search
for (int i = 0; i < movers.Count; i++)
for (int j = i + 1; j < movers.Count; j++)
    Check(movers[i], movers[j]);",
                    Diagram = new Diagram()
                        .Box(nameof(Meadow), "moves them", 0, 0)
                        .Box(nameof(NeighbourSearch), "counts checks", 1, 1)
                        .Box(nameof(NaiveSearch), "all pairs", 1, 2)
                        .Box(nameof(Mover), "firefly", 1, 3)
                        .Link(nameof(Meadow), nameof(Mover), LinkKind.Holds)
                        .Link(nameof(NaiveSearch), nameof(NeighbourSearch), LinkKind.Implements)
                        .Link(nameof(NaiveSearch), nameof(Mover), LinkKind.Uses, "compare")
                },
                With = new ModeInfo
                {
                    Summary = "Only the 3x3 cells around each one are checked.",
                    Code =
@"// GridSearch.Search, rebuilt each pass
int cell = CellOf(movers[i].Z) * Cells
    + CellOf(movers[i].X);
next[i] = first[cell];
first[cell] = i;

// then, for each of the 9 cells
for (int j = first[z * Cells + x];
    j >= 0; j = next[j])
    if (j > i) Check(movers[i], movers[j]);",
                    Diagram = new Diagram()
                        .Box(nameof(Meadow), "moves them", 0, 0)
                        .Box(nameof(NeighbourSearch), "counts checks", 1, 1)
                        .Box(nameof(GridSearch), "the partition", 1, 2)
                        .Box(nameof(Mover), "firefly", 1, 3)
                        .Link(nameof(Meadow), nameof(Mover), LinkKind.Holds)
                        .Link(nameof(GridSearch), nameof(NeighbourSearch), LinkKind.Implements)
                        .Link(nameof(GridSearch), nameof(Mover), LinkKind.Uses, "file, compare")
                }
            };
        }
    }
}
