namespace DesignPatterns.D09_Prototype
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class PrototypeDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Prototype",
                Scenario = "Hit a slime and it splits into a copy that keeps its current state.",
                Problem = "Copying from outside names a concrete class and reads only public members. " +
                    "The fire slime comes back plain, rage is lost, and both slimes share one list of effects.",
                Solution = "Each slime implements Clone() through a protected copy constructor. " +
                    "It can reach its private fields, makes its own list, and a subclass returns its own type. " +
                    "The return type stays Slime, because covariant returns do not compile here.",
                WhenNot = "For objects that are cheap to build from data: a constructor or a definition asset is simpler.",
                Without = new ModeInfo
                {
                    Summary = "A splitter rebuilds the slime from outside.",
                    Code =
@"public NaiveSlime Copy(NaiveSlime slime)
{
    return new NaiveSlime
    {
        Size = slime.Size,
        Effects = slime.Effects
    };
}",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveSplitter), "copier", 1, 0)
                        .Box(nameof(NaiveSlime), "data", 0, 1)
                        .Box(nameof(NaiveFireSlime), "subclass", 2, 1)
                        .Link(nameof(NaiveSplitter), nameof(NaiveSlime), LinkKind.Creates)
                        .Link(nameof(NaiveSplitter), nameof(NaiveFireSlime), LinkKind.Uses)
                        .Link(nameof(NaiveFireSlime), nameof(NaiveSlime), LinkKind.Implements)
                },
                With = new ModeInfo
                {
                    Summary = "The slime copies itself; the shelf hands out clones.",
                    Code =
@"protected Slime(Slime source)
{
    Size = source.Size;
    rage = source.rage;
    effects =
        new List<string>(source.effects);
}

public virtual Slime Clone()
    => new Slime(this);

// FireSlime
public override Slime Clone()
    => new FireSlime(this);",
                    Diagram = new Diagram()
                        .Box(nameof(SlimeShelf), "registry", 1, 0)
                        .Box(nameof(Slime), "prototype", 1, 1)
                        .Box(nameof(FireSlime), "prototype", 1, 2)
                        .Link(nameof(SlimeShelf), nameof(Slime), LinkKind.Holds)
                        .Link(nameof(FireSlime), nameof(Slime), LinkKind.Implements)
                }
            };
        }
    }
}
