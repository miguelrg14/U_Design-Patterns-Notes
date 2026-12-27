namespace DesignPatterns.D07_AbstractFactory
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class AbstractFactoryDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Abstract Factory",
                Scenario = "Assemble a room from a wall, a door and a guardian. All three must come from one biome, or the room does not hold.",
                Problem = "Each create method switches on the current biome. The biome can change between two calls, " +
                    "and then a lava wall gets an ice door.",
                Solution = "IRoomKit groups the three create methods. The assembler receives one kit and keeps it, " +
                    "so its pieces always match. Unlike Factory Method, which defers one product to a subclass, " +
                    "the point here is that several products stay consistent.",
                WhenNot = "If the family often gains new product types: each one changes the interface and every kit.",
                Without = new ModeInfo
                {
                    Summary = "The biome is read again for every piece.",
                    Code =
@"public Biome CurrentBiome { get; set; }

private IRoomPiece CreateDoor()
{
    switch (CurrentBiome)
    {
        case Biome.Lava:
            return new LavaDoor();
        default:
            return new IceDoor();
    }
}
// same switch in CreateWall, CreateGuardian",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveRoomAssembler), "switches", 1, 0)
                },
                With = new ModeInfo
                {
                    Summary = "One kit per room. A new biome applies to the next room.",
                    Code =
@"public interface IRoomKit
{
    IWall CreateWall();
    IDoor CreateDoor();
    IGuardian CreateGuardian();
}

public sealed class LavaKit : IRoomKit
{
    public IWall CreateWall()
        => new LavaWall();
    public IDoor CreateDoor()
        => new LavaDoor();
    public IGuardian CreateGuardian()
        => new LavaGuardian();
}",
                    Diagram = new Diagram()
                        .Box(nameof(RoomAssembler), "client", 1, 0)
                        .Box(nameof(IRoomKit), "interface", 1, 1)
                        .Box(nameof(LavaKit), "concrete factory", 0, 2)
                        .Box(nameof(IceKit), "concrete factory", 2, 2)
                        .Box(nameof(IWall), "interface", 0, 3)
                        .Box(nameof(IDoor), "interface", 1, 3)
                        .Box(nameof(IGuardian), "interface", 2, 3)
                        .Link(nameof(RoomAssembler), nameof(IRoomKit), LinkKind.Holds)
                        .Link(nameof(LavaKit), nameof(IRoomKit), LinkKind.Implements)
                        .Link(nameof(IceKit), nameof(IRoomKit), LinkKind.Implements)
                        .Link(nameof(LavaKit), nameof(IWall), LinkKind.Creates)
                        .Link(nameof(LavaKit), nameof(IDoor), LinkKind.Creates)
                        .Link(nameof(LavaKit), nameof(IGuardian), LinkKind.Creates)
                        .Link(nameof(IceKit), nameof(IWall), LinkKind.Creates)
                        .Link(nameof(IceKit), nameof(IDoor), LinkKind.Creates)
                        .Link(nameof(IceKit), nameof(IGuardian), LinkKind.Creates)
                }
            };
        }
    }
}
