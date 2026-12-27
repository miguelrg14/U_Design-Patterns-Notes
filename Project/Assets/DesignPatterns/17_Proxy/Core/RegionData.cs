namespace DesignPatterns.D17_Proxy
{
    public enum Terrain { Forest, Towers, Rocks, Village }

    /// <summary>What a loaded region holds, derived from its name so that a replay matches.</summary>
    public sealed class RegionData
    {
        public readonly Terrain Terrain;
        public readonly int Landmarks;

        public RegionData(string name)
        {
            int seed = 0;
            foreach (char letter in name) seed += letter;
            Terrain = (Terrain)(seed % 4);
            Landmarks = 1 + seed / 4 % 3;
        }
    }
}
