namespace DesignPatterns.D07_AbstractFactory
{
    public enum Biome { Lava, Ice }

    public interface IRoomPiece
    {
        Biome Biome { get; }
    }

    public interface IWall : IRoomPiece { }

    public interface IDoor : IRoomPiece { }

    public interface IGuardian : IRoomPiece { }
}
