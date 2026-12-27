namespace DesignPatterns.D19_Command
{
    /// <summary>Writes straight to the grid and remembers the last cell it touched.</summary>
    public sealed class NaiveTileEditor
    {
        private readonly TileGrid grid;
        private int lastX, lastY;

        public NaiveTileEditor(TileGrid grid) => this.grid = grid;

        public bool CanUndo { get; private set; }

        public void Paint(int x, int y, int colour)
        {
            grid.Set(x, y, colour);
            lastX = x;
            lastY = y;
            CanUndo = true;
        }

        public void FillRow(int y, int colour)
        {
            for (int x = 0; x < TileGrid.Size; x++) Paint(x, y, colour);
        }

        public bool Undo()
        {
            if (!CanUndo) return false;
            // "Undo" means erase: what was there before was never kept
            grid.Set(lastX, lastY, 0);
            CanUndo = false;
            return true;
        }
    }
}
