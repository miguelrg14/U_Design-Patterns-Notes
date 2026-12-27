namespace DesignPatterns.D16_Flyweight
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class FlyweightDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Flyweight",
                Scenario = "Plant thousands of trees of three species.",
                Problem = "Every tree carries its own copy of the species outline, 1 KB each. " +
                    "Two thousand trees hold about 2000 KB of data that only has three different values.",
                Solution = "TreeSpecies keeps what a species shares and never changes. SpeciesCatalog hands out one " +
                    "object per name. PlantedTree keeps only what differs: position, scale and a reference.",
                WhenNot = "Not for a few objects, or for state that differs in each one. The gain here is memory " +
                    "only: both forests are drawn the same way.",
                Without = new ModeInfo
                {
                    Summary = "Each tree builds and keeps its own outline.",
                    Code =
@"public sealed class NaiveTree
{
    public readonly string Name;
    public readonly int ColourCode;
    public readonly float[] Outline;
    public readonly float X, Z, Scale;

    // constructor, once per tree
    Outline = Outlines.Build(name);
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveForest), "owner", 1, 0)
                        .Box(nameof(NaiveTree), "all its data", 1, 1)
                        .Link(nameof(NaiveForest), nameof(NaiveTree), LinkKind.Holds)
                },
                With = new ModeInfo
                {
                    Summary = "Trees of a species point at one shared object.",
                    Code =
@"// SpeciesCatalog
public TreeSpecies Get(string name)
{
    if (!species.TryGetValue(name,
        out TreeSpecies found))
        species[name] = found =
        new TreeSpecies(name, ColourOf(name));
    return found;
}

// PlantedTree
public readonly float X, Z, Scale;
public readonly TreeSpecies Species;",
                    Diagram = new Diagram()
                        .Box(nameof(Forest), "client", 1, 0)
                        .Box(nameof(SpeciesCatalog), "factory", 0, 1)
                        .Box(nameof(PlantedTree), "extrinsic state", 2, 1)
                        .Box(nameof(TreeSpecies), "flyweight", 1, 2)
                        .Link(nameof(Forest), nameof(PlantedTree), LinkKind.Holds)
                        .Link(nameof(SpeciesCatalog), nameof(TreeSpecies), LinkKind.Creates)
                        .Link(nameof(PlantedTree), nameof(TreeSpecies), LinkKind.Holds)
                }
            };
        }
    }
}
