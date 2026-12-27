namespace DesignPatterns.D19_Command
{
    public sealed class FillRow : IEditCommand
    {
        private readonly int y, colour;
        private readonly int[] previous = new int[TileGrid.Size];

        public FillRow(int y, int colour)
        {
            this.y = y;
            this.colour = colour;
        }

        public void Execute(TileGrid grid)
        {
            for (int x = 0; x < TileGrid.Size; x++)
            {
                previous[x] = grid[x, y];
                grid.Set(x, y, colour);
            }
        }

        public void Undo(TileGrid grid)
        {
            for (int x = 0; x < TileGrid.Size; x++) grid.Set(x, y, previous[x]);
        }
    }
}
