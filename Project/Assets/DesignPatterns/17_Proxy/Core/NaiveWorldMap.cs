namespace DesignPatterns.D17_Proxy
{
    /// <summary>Loads every region up front, because that is the simplest way to have them ready.</summary>
    public sealed class NaiveWorldMap
    {
        private readonly MapRegion[] regions = new MapRegion[WorldMap.Names.Length];

        public NaiveWorldMap(LoadMeter meter)
        {
            for (int i = 0; i < regions.Length; i++) regions[i] = new MapRegion(WorldMap.Names[i], meter);
        }

        public RegionData Open(int index) => regions[index].Open();
    }
}
