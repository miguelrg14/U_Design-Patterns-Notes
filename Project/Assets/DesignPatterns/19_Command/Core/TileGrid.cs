using System;

namespace DesignPatterns.D19_Command
{
    /// <summary>Receiver: a square of tiles. Colour 0 is empty.</summary>
    public sealed class TileGrid
    {
        public const int Size = 8;

        private readonly int[] cells = new int[Size * Size];

        public event Action<int, int, int> CellChanged;

        public int this[int x, int y] => cells[y * Size + x];

        public void Set(int x, int y, int colour)
        {
            if (this[x, y] == colour) return;
            cells[y * Size + x] = colour;
            CellChanged?.Invoke(x, y, colour);
        }
    }
}
