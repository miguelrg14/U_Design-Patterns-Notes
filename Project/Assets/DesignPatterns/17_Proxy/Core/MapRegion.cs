namespace DesignPatterns.D17_Proxy
{
    /// <summary>Real subject: pays the whole load in its constructor.</summary>
    public sealed class MapRegion : IMapRegion
    {
        public const int LoadCost = 40;

        private readonly RegionData data;

        public MapRegion(string name, LoadMeter meter)
        {
            Name = name;
            data = new RegionData(name);
            meter.Add(name, LoadCost);
        }

        public string Name { get; }

        public RegionData Open() => data;
    }
}
