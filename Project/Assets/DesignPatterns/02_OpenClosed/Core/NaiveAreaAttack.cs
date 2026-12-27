using System;
using System.Collections.Generic;

namespace DesignPatterns.D02_OpenClosed
{
    /// <summary>Every shape lives in a switch, and there is one switch per operation.</summary>
    public sealed class NaiveAreaAttack
    {
        public IReadOnlyList<Cell> Preview(NaiveShape shape)
        {
            var cells = new List<Cell>();
            for (int y = 0; y < AreaAttack.Size; y++)
                for (int x = 0; x < AreaAttack.Size; x++)
                {
                    int dx = Math.Abs(x - AreaAttack.Size / 2), dy = Math.Abs(y - AreaAttack.Size / 2);
                    bool covers;
                    switch (shape)
                    {
                        case NaiveShape.Square: covers = Math.Max(dx, dy) <= 1; break;
                        case NaiveShape.Cross: covers = (dx == 0 || dy == 0) && dx + dy <= 2; break;
                        case NaiveShape.Ring: covers = Math.Max(dx, dy) == 2; break;
                        default: covers = false; break;
                    }
                    if (covers) cells.Add(new Cell(x, y));
                }
            return cells;
        }

        public IReadOnlyList<Cell> Hit(NaiveShape shape)
        {
            var cells = new List<Cell>();
            for (int y = 0; y < AreaAttack.Size; y++)
                for (int x = 0; x < AreaAttack.Size; x++)
                {
                    int dx = Math.Abs(x - AreaAttack.Size / 2), dy = Math.Abs(y - AreaAttack.Size / 2);
                    bool covers;
                    switch (shape)
                    {
                        case NaiveShape.Square: covers = Math.Max(dx, dy) <= 1; break;
                        case NaiveShape.Cross: covers = (dx == 0 || dy == 0) && dx + dy <= 2; break;
                        // Ring arrived later and only the preview learned about it
                        default: covers = false; break;
                    }
                    if (covers) cells.Add(new Cell(x, y));
                }
            return cells;
        }
    }
}
