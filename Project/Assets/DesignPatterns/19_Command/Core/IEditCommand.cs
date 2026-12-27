namespace DesignPatterns.D19_Command
{
    /// <summary>One edit that knows how to do itself and how to take itself back.</summary>
    public interface IEditCommand
    {
        void Execute(TileGrid grid);
        void Undo(TileGrid grid);
    }
}
