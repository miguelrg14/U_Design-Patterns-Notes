using System.Collections.Generic;
using NUnit.Framework;

namespace DesignPatterns.D20_Iterator
{
    public class IteratorTests
    {
        private static DungeonMap Map() => new DungeonMap(9, 1,
            new[] { (1, 0), (1, 2), (1, 4), (0, 3), (3, 6), (4, 5), (4, 7), (5, 8) });

        private static List<int> Indices(IEnumerable<Room> walk)
        {
            var indices = new List<int>();
            foreach (Room room in walk) indices.Add(room.Index);
            return indices;
        }

        [Test]
        public void TwoWalks_DoNotDisturbEachOther()
        {
            DungeonMap map = Map();
            List<int> alone = Indices(map.NearestFirst());
            var together = new List<int>();
            IEnumerator<Room> first = map.NearestFirst().GetEnumerator();
            IEnumerator<Room> second = map.DeepestFirst().GetEnumerator();

            while (first.MoveNext())
            {
                together.Add(first.Current.Index);
                second.MoveNext();
            }

            Assert.That(together, Is.EqualTo(alone));
        }

        [Test]
        public void BothOrders_VisitEveryRoomOnce()
        {
            DungeonMap map = Map();

            Assert.That(Indices(map.NearestFirst()), Is.EqualTo(new[] { 1, 0, 2, 4, 3, 5, 7, 6, 8 }));
            Assert.That(Indices(map.DeepestFirst()), Is.EqualTo(new[] { 1, 0, 3, 6, 2, 4, 5, 8, 7 }));
        }

        [Test]
        public void Naive_SharedCursor_SplitsTheRooms()
        {
            var map = new NaiveDungeonMap(Map());
            int seenByA = 0, seenByB = 0;

            for (int turn = 0; turn < 9; turn++)
            {
                if (map.Next() != null) seenByA++;
                if (map.Next() != null) seenByB++;
            }

            Assert.That(seenByA, Is.EqualTo(5));
            Assert.That(seenByB, Is.EqualTo(4));
        }
    }
}
