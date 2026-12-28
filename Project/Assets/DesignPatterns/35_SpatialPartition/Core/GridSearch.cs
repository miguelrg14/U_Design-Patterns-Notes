using System;
using System.Collections.Generic;

namespace DesignPatterns.D35_SpatialPartition
{
    /// <summary>
    /// Cells at least as large as the radius, so a neighbour is never further than one cell away.
    /// Each cell is a linked list of mover indices held in two arrays.
    /// </summary>
    public sealed class GridSearch : NeighbourSearch
    {
        private readonly int[] first;
        private int[] next = new int[0];

        public GridSearch(float radius) : base(radius)
        {
            // The small margin keeps rounding from putting two neighbours two cells apart
            Cells = Math.Max(1, (int)(Meadow.Size / (radius * 1.001f)));
            first = new int[Cells * Cells];
        }

        /// <summary>Cells along one side.</summary>
        public int Cells { get; }

        public float CellSize => Meadow.Size / Cells;

        public int CellOf(float position) => Math.Max(0, Math.Min(Cells - 1, (int)(position / CellSize)));

        protected override void Search(IReadOnlyList<Mover> movers)
        {
            // Rebuilt on every pass: they all move, and filling two arrays costs one short loop
            if (next.Length < movers.Count) next = new int[movers.Count];
            for (int c = 0; c < first.Length; c++) first[c] = -1;
            for (int i = 0; i < movers.Count; i++)
            {
                int cell = CellOf(movers[i].Z) * Cells + CellOf(movers[i].X);
                next[i] = first[cell];
                first[cell] = i;
            }

            for (int i = 0; i < movers.Count; i++)
            {
                int column = CellOf(movers[i].X), row = CellOf(movers[i].Z);
                for (int z = Math.Max(0, row - 1); z <= Math.Min(Cells - 1, row + 1); z++)
                for (int x = Math.Max(0, column - 1); x <= Math.Min(Cells - 1, column + 1); x++)
                for (int j = first[z * Cells + x]; j >= 0; j = next[j])
                    // Only the higher index, so that no pair is checked twice
                    if (j > i) Check(movers[i], movers[j]);
            }
        }
    }
}
