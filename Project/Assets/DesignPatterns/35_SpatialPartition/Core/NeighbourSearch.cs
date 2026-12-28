using System.Collections.Generic;

namespace DesignPatterns.D35_SpatialPartition
{
    /// <summary>Finds the movers within a radius of each other. The subclasses choose which pairs to check.</summary>
    public abstract class NeighbourSearch
    {
        private readonly List<(int A, int B)> pairs = new List<(int A, int B)>();
        private readonly List<int> compared = new List<int>();

        protected NeighbourSearch(float radius) => Radius = radius;

        public float Radius { get; }
        public int Checks { get; private set; }
        public IReadOnlyList<(int A, int B)> Pairs => pairs;

        /// <summary>Index of the mover whose checks are listed in Compared.</summary>
        public int Marked { get; set; }

        public IReadOnlyList<int> Compared => compared;

        public void Find(IReadOnlyList<Mover> movers)
        {
            Checks = 0;
            pairs.Clear();
            compared.Clear();
            for (int i = 0; i < movers.Count; i++) movers[i].Near = false;
            Search(movers);
        }

        protected abstract void Search(IReadOnlyList<Mover> movers);

        protected void Check(Mover a, Mover b)
        {
            Checks++;
            if (a.Index == Marked) compared.Add(b.Index);
            else if (b.Index == Marked) compared.Add(a.Index);
            float x = a.X - b.X, z = a.Z - b.Z;
            if (x * x + z * z > Radius * Radius) return;
            a.Near = b.Near = true;
            pairs.Add((a.Index, b.Index));
        }
    }
}
