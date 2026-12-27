namespace DesignPatterns.D07_AbstractFactory
{
    public sealed class LavaWall : IWall
    {
        public Biome Biome => Biome.Lava;
    }

    public sealed class LavaDoor : IDoor
    {
        public Biome Biome => Biome.Lava;
    }

    public sealed class LavaGuardian : IGuardian
    {
        public Biome Biome => Biome.Lava;
    }
}
