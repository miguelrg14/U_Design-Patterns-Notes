using System.Collections.Generic;

namespace DesignPatterns.D35_SpatialPartition
{
    public sealed class NaiveSearch : NeighbourSearch
    {
        public NaiveSearch(float radius) : base(radius) { }

        protected override void Search(IReadOnlyList<Mover> movers)
        {
            for (int i = 0; i < movers.Count; i++)
            for (int j = i + 1; j < movers.Count; j++)
                Check(movers[i], movers[j]);
        }
    }
}
