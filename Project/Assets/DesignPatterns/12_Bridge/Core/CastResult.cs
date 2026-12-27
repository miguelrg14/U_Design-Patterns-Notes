using System.Collections.Generic;

namespace DesignPatterns.D12_Bridge
{
    public enum Effect { Burn, Freeze, Shock }

    public readonly struct CellEffect
    {
        public readonly Cell Cell;
        public readonly Effect Effect;

        public CellEffect(Cell cell, Effect effect)
        {
            Cell = cell;
            Effect = effect;
        }
    }

    public sealed class CastResult
    {
        public IReadOnlyList<CellEffect> Cells { get; }

        public CastResult(IReadOnlyList<CellEffect> cells) => Cells = cells;
    }
}
