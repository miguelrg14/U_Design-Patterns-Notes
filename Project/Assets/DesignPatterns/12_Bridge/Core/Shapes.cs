using System.Collections.Generic;

namespace DesignPatterns.D12_Bridge
{
    /// <summary>The cells of each shape, shared with the naive spells so both versions hit the same floor.</summary>
    public static class Shapes
    {
        public static IEnumerable<Cell> Line(Cell target)
        {
            for (int z = -2; z <= 0; z++) yield return target.Offset(0, z);
        }

        public static IEnumerable<Cell> Square(Cell target)
        {
            for (int z = -1; z <= 1; z++)
                for (int x = -1; x <= 1; x++) yield return target.Offset(x, z);
        }

        public static IEnumerable<Cell> Row(Cell target)
        {
            for (int x = -2; x <= 2; x++) yield return target.Offset(x, 0);
        }
    }
}
