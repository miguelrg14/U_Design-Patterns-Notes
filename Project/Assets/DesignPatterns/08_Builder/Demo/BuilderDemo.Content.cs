namespace DesignPatterns.D08_Builder
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class BuilderDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Builder",
                Scenario = "A shipyard builds a ship part by part, and writes its parts list with the same steps.",
                Problem = "A constructor with four ints accepts them in any order. A swapped call compiles, " +
                    "the scout ships with 1 engine and 3 guns, and a ship with no engine is accepted too.",
                Solution = "Named steps say what each number is, and Build() checks the result. " +
                    "The Shipyard director keeps each recipe in one place and can feed any builder, " +
                    "so one recipe yields a ship or its parts list.",
                WhenNot = "For objects with two or three values. Named arguments and object initialisers " +
                    "solve many long constructors in C#.",
                Without = new ModeInfo
                {
                    Summary = "One constructor, four numbers, no check.",
                    Code =
@"public NaiveShip(int hull, int engines,
    int guns, int cargo)
{
    Hull = hull;
    Engines = engines;
    Guns = guns;
    Cargo = cargo;
}

// Wanted: 3 engines, 1 gun
var ship = new NaiveShip(1, 1, 3, 0);",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveShip), "product", 1, 0)
                },
                With = new ModeInfo
                {
                    Summary = "A director runs named steps on any builder.",
                    Code =
@"public void ConstructScout(
    IShipBuilder builder)
{
    builder.Reset();
    builder.AddHull(1);
    builder.AddEngines(3);
    builder.AddGuns(1);
}

// ShipBuilder.Build()
if (engines <= 0)
    throw new InvalidOperationException(
        ""A ship needs an engine."");",
                    Diagram = new Diagram()
                        .Box(nameof(Shipyard), "director", 1, 0)
                        .Box(nameof(IShipBuilder), "interface", 1, 1)
                        .Box(nameof(ShipBuilder), "builder", 0, 2)
                        .Box(nameof(PartsListBuilder), "builder", 2, 2)
                        .Box(nameof(Ship), "product", 0, 3)
                        .Box(nameof(PartsList), "product", 2, 3)
                        .Link(nameof(Shipyard), nameof(IShipBuilder), LinkKind.Uses)
                        .Link(nameof(ShipBuilder), nameof(IShipBuilder), LinkKind.Implements)
                        .Link(nameof(PartsListBuilder), nameof(IShipBuilder), LinkKind.Implements)
                        .Link(nameof(ShipBuilder), nameof(Ship), LinkKind.Creates)
                        .Link(nameof(PartsListBuilder), nameof(PartsList), LinkKind.Creates)
                }
            };
        }
    }
}
