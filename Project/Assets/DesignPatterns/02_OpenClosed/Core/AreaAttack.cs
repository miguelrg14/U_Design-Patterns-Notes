using System.Collections.Generic;

namespace DesignPatterns.D02_OpenClosed
{
    /// <summary>A square floor with the attack centred on it.</summary>
    public sealed class AreaAttack
    {
        public const int Size = 9;

        public IReadOnlyList<Cell> Preview(IAreaShape shape) => CellsOf(shape);

        public IReadOnlyList<Cell> Hit(IAreaShape shape) => CellsOf(shape);

        private static List<Cell> CellsOf(IAreaShape shape)
        {
            var cells = new List<Cell>();
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    if (shape.Covers(x - Size / 2, y - Size / 2)) cells.Add(new Cell(x, y));
            return cells;
        }
    }
}
