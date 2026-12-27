namespace DesignPatterns.D19_Command
{
    public sealed class PaintTile : IEditCommand
    {
        private readonly int x, y, colour;
        private int previous;

        public PaintTile(int x, int y, int colour)
        {
            this.x = x;
            this.y = y;
            this.colour = colour;
        }

        public void Execute(TileGrid grid)
        {
            previous = grid[x, y];
            grid.Set(x, y, colour);
        }

        public void Undo(TileGrid grid) => grid.Set(x, y, previous);
    }
}
