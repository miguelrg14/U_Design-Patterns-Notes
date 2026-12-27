using System.Collections.Generic;

namespace DesignPatterns.D08_Builder
{
    /// <summary>Same steps, a different product.</summary>
    public sealed class PartsListBuilder : IShipBuilder
    {
        private readonly List<string> lines = new List<string>();

        public void Reset() => lines.Clear();

        public void AddHull(int size) => lines.Add("hull, size " + size);

        public void AddEngines(int count) => lines.Add(count + " x engine");

        public void AddGuns(int count) => lines.Add(count + " x gun");

        public void AddCargo(int count) => lines.Add(count + " x cargo pod");

        public PartsList Build() => new PartsList(lines.ToArray());
    }
}
