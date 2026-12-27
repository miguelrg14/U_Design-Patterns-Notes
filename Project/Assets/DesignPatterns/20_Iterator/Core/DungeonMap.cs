using System;
using System.Collections;
using System.Collections.Generic;

namespace DesignPatterns.D20_Iterator
{
    /// <summary>Aggregate: rooms and exits stay inside; callers only get walks.</summary>
    public sealed class DungeonMap
    {
        private readonly Room[] rooms;
        private readonly List<Room>[] exits;
        private readonly Room entrance;

        public DungeonMap(int roomCount, int entranceRoom, (int, int)[] corridors)
        {
            rooms = new Room[roomCount];
            exits = new List<Room>[roomCount];
            for (int i = 0; i < roomCount; i++)
            {
                rooms[i] = new Room(i);
                exits[i] = new List<Room>();
            }
            foreach ((int a, int b) in corridors)
            {
                exits[a].Add(rooms[b]);
                exits[b].Add(rooms[a]);
            }
            entrance = rooms[entranceRoom];
        }

        public IEnumerable<Room> NearestFirst() => new Walk(() => new NearestFirstWalk(entrance, exits));

        public IEnumerable<Room> DeepestFirst() => new Walk(() => new DeepestFirstWalk(entrance, exits));

        private sealed class Walk : IEnumerable<Room>
        {
            private readonly Func<IEnumerator<Room>> start;

            public Walk(Func<IEnumerator<Room>> start) => this.start = start;

            public IEnumerator<Room> GetEnumerator() => start();

            IEnumerator IEnumerable.GetEnumerator() => start();
        }
    }
}
