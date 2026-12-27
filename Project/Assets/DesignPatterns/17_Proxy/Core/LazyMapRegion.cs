namespace DesignPatterns.D17_Proxy
{
    /// <summary>Virtual proxy: stands in for a region until somebody opens it.</summary>
    public sealed class LazyMapRegion : IMapRegion
    {
        private readonly LoadMeter meter;
        private MapRegion region;

        public LazyMapRegion(string name, LoadMeter meter)
        {
            Name = name;
            this.meter = meter;
        }

        public string Name { get; }

        public RegionData Open()
        {
            region ??= new MapRegion(Name, meter);
            return region.Open();
        }
    }
}
