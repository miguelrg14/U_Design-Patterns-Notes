using System.Collections.Generic;

namespace DesignPatterns.D12_Bridge
{
    // One class per combination. Only four of the nine were ever written.
    public sealed class NaiveFireBolt
    {
        public CastResult Cast(Cell target)
        {
            var effects = new List<CellEffect>();
            foreach (Cell c in Shapes.Line(target)) effects.Add(new CellEffect(c, Effect.Burn));
            return new CastResult(effects);
        }
    }

    public sealed class NaiveIceBolt
    {
        public CastResult Cast(Cell target)
        {
            var effects = new List<CellEffect>();
            foreach (Cell c in Shapes.Line(target)) effects.Add(new CellEffect(c, Effect.Freeze));
            return new CastResult(effects);
        }
    }

    public sealed class NaiveStormBolt
    {
        public CastResult Cast(Cell target)
        {
            var effects = new List<CellEffect>();
            foreach (Cell c in Shapes.Line(target)) effects.Add(new CellEffect(c, Effect.Shock));
            return new CastResult(effects);
        }
    }

    public sealed class NaiveFireNova
    {
        public CastResult Cast(Cell target)
        {
            var effects = new List<CellEffect>();
            foreach (Cell cell in Shapes.Square(target)) effects.Add(new CellEffect(cell, Effect.Burn));
            return new CastResult(effects);
        }
    }
}
