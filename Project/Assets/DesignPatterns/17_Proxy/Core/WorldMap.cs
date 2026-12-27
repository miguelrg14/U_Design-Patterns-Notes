namespace DesignPatterns.D17_Proxy
{
    /// <summary>Client: works with IMapRegion and never learns whether a region is loaded.</summary>
    public sealed class WorldMap
    {
        public static readonly string[] Names =
        {
            "Harbor", "Pinewood", "Old Mill", "Redcliff",
            "Marsh", "Crown City", "Saltflats", "Glacier",
            "Orchard", "Ruins", "Lighthouse", "Quarry"
        };

        private readonly IMapRegion[] regions = new IMapRegion[Names.Length];

        public WorldMap(LoadMeter meter)
        {
            for (int i = 0; i < regions.Length; i++) regions[i] = new LazyMapRegion(Names[i], meter);
        }

        public RegionData Open(int index) => regions[index].Open();
    }
}
