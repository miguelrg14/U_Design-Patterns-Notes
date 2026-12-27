using System.Collections.Generic;

namespace DesignPatterns.D12_Bridge
{
    /// <summary>Abstraction: a shape picks the cells and leaves the effect to its element.</summary>
    public abstract class Spell
    {
        private readonly IElement element;

        protected Spell(IElement element) => this.element = element;

        public abstract CastResult Cast(Cell target);

        protected CastResult Touch(IEnumerable<Cell> cells)
        {
            var effects = new List<CellEffect>();
            foreach (Cell cell in cells) effects.Add(element.Touch(cell));
            return new CastResult(effects);
        }
    }
}
