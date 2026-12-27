namespace DesignPatterns.D07_AbstractFactory
{
    public sealed class IceWall : IWall
    {
        public Biome Biome => Biome.Ice;
    }

    public sealed class IceDoor : IDoor
    {
        public Biome Biome => Biome.Ice;
    }

    public sealed class IceGuardian : IGuardian
    {
        public Biome Biome => Biome.Ice;
    }
}
