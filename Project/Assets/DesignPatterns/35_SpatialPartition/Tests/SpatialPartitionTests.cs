using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace DesignPatterns.D35_SpatialPartition
{
    public class SpatialPartitionTests
    {
        private const float Radius = 0.32f;

        private static (int, int)[] Sorted(NeighbourSearch search) => search.Pairs
            .Select(p => p.A < p.B ? (p.A, p.B) : (p.B, p.A)).OrderBy(p => p).ToArray();

        private static void AssertSameNeighbours(IReadOnlyList<Mover> movers)
        {
            var naive = new NaiveSearch(Radius);
            var grid = new GridSearch(Radius);
            naive.Find(movers);
            bool[] near = movers.Select(m => m.Near).ToArray();
            grid.Find(movers);

            Assert.That(Sorted(grid), Is.EqualTo(Sorted(naive)));
            Assert.That(movers.Select(m => m.Near), Is.EqualTo(near));
        }

        [TestCase(1, 100)]
        [TestCase(2, 600)]
        [TestCase(3, 1200)]
        public void Grid_FindsTheSameNeighbours_AsNaive(int seed, int count)
        {
            var meadow = new Meadow(count, seed);
            for (int step = 0; step < 5; step++)
            {
                meadow.Step(0.5f);
                AssertSameNeighbours(meadow.Movers);
            }
        }

        [Test]
        public void Grid_MatchesNaive_OnBordersAndCellEdges()
        {
            float cell = new GridSearch(Radius).CellSize;
            var movers = new List<Mover>();
            float[] places = { 0f, Radius, cell, cell * 2f, cell * 2f + Radius, Meadow.Size - Radius, Meadow.Size };
            foreach (float x in places)
            foreach (float z in places)
                movers.Add(new Mover(movers.Count, x, z));

            AssertSameNeighbours(movers);
        }

        [Test]
        public void Grid_ChecksFewerPairs_AndNoPairTwice()
        {
            var meadow = new Meadow(600, 35);
            var grid = new GridSearch(Radius) { Marked = 0 };
            grid.Find(meadow.Movers);

            Assert.That(grid.Checks, Is.LessThan(600 * 599 / 2 / 20));
            Assert.That(Sorted(grid), Is.Unique);
            Assert.That(grid.Compared, Is.Unique);
        }

        [Test]
        public void AllInOnePoint_GridDegeneratesToNaive()
        {
            var movers = Enumerable.Range(0, 50).Select(i => new Mover(i, 5f, 5f)).ToArray();
            var grid = new GridSearch(Radius);
            grid.Find(movers);

            Assert.That(grid.Checks, Is.EqualTo(50 * 49 / 2));
            Assert.That(Sorted(grid), Is.Unique);
        }
    }
}
