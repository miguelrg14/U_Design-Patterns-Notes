using System;
using System.Collections.Generic;

namespace DesignPatterns.D08_Builder
{
    public sealed class ShipBuilder : IShipBuilder
    {
        private readonly List<ShipPart> parts = new List<ShipPart>();
        private int hull, engines, guns, cargo;

        public void Reset()
        {
            parts.Clear();
            hull = engines = guns = cargo = 0;
        }

        public void AddHull(int size)
        {
            // One hull per ship: a second call only resizes it
            if (hull == 0) parts.Add(ShipPart.Hull);
            hull = size;
        }

        public void AddEngines(int count) => engines += Add(ShipPart.Engine, count);

        public void AddGuns(int count) => guns += Add(ShipPart.Gun, count);

        public void AddCargo(int count) => cargo += Add(ShipPart.Cargo, count);

        public Ship Build()
        {
            if (hull <= 0) throw new InvalidOperationException("A ship needs a hull.");
            if (engines <= 0) throw new InvalidOperationException("A ship needs an engine.");
            return new Ship(hull, engines, guns, cargo, parts.ToArray());
        }

        private int Add(ShipPart part, int count)
        {
            for (int i = 0; i < count; i++) parts.Add(part);
            return count;
        }
    }
}
