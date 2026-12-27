namespace DesignPatterns.D17_Proxy
{
    /// <summary>Texts, snippets and diagrams of the demo.</summary>
    public sealed partial class ProxyDemo
    {
        public override DemoContent Describe()
        {
            return new DemoContent
            {
                Title = "Proxy",
                Scenario = "A world map of 12 regions. The player opens only a few, and each load costs 40 units.",
                Problem = "The map creates every region at start so that any of them can be opened. " +
                    "That is 480 units of loading before the first click, most of it for places nobody visits.",
                Solution = "LazyMapRegion has the same interface as MapRegion. It knows the name, creates the real " +
                    "region on the first Open and reuses it. A proxy decides if and when the subject runs; " +
                    "a decorator always forwards and adds something.",
                WhenNot = "For cheap objects the extra class is pure cost. A virtual proxy also moves the wait " +
                    "to the first use, which can show up as a hitch in the middle of play.",
                Without = new ModeInfo
                {
                    Summary = "All twelve regions are loaded before the player sees the map.",
                    Code =
@"public NaiveWorldMap(LoadMeter meter)
{
    for (int i = 0; i < regions.Length; i++)
        regions[i] = new MapRegion(
            WorldMap.Names[i], meter);
}

public RegionData Open(int index)
    => regions[index].Open();",
                    Diagram = new Diagram()
                        .Box(nameof(NaiveWorldMap), "client", 1, 0)
                        .Box(nameof(MapRegion), "region", 1, 1)
                        .Link(nameof(NaiveWorldMap), nameof(MapRegion), LinkKind.Creates, "x12")
                },
                With = new ModeInfo
                {
                    Summary = "A stand-in per region; the real one is built on first Open.",
                    Code =
@"// LazyMapRegion : IMapRegion
public RegionData Open()
{
    region ??= new MapRegion(Name, meter);
    return region.Open();
}

// WorldMap holds IMapRegion only
public RegionData Open(int index)
    => regions[index].Open();",
                    Diagram = new Diagram()
                        .Box(nameof(WorldMap), "client", 1, 0)
                        .Box(nameof(IMapRegion), "interface", 1, 1)
                        .Box(nameof(LazyMapRegion), "virtual proxy", 0, 2)
                        .Box(nameof(MapRegion), "real subject", 2, 2)
                        .Link(nameof(WorldMap), nameof(IMapRegion), LinkKind.Holds)
                        .Link(nameof(LazyMapRegion), nameof(IMapRegion), LinkKind.Implements)
                        .Link(nameof(MapRegion), nameof(IMapRegion), LinkKind.Implements)
                        .Link(nameof(LazyMapRegion), nameof(MapRegion), LinkKind.Creates)
                }
            };
        }
    }
}
