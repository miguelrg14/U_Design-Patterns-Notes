using System;
using System.Collections;
using System.Collections.Generic;

namespace DesignPatterns.D20_Iterator
{
    /// <summary>Breadth-first: every room one corridor away, then two, and so on.</summary>
    public sealed class NearestFirstWalk : IEnumerator<Room>
    {
        private readonly IReadOnlyList<Room>[] exits;
        private readonly Queue<Room> pending = new Queue<Room>();
        private readonly HashSet<Room> visited = new HashSet<Room>();

        internal NearestFirstWalk(Room entrance, IReadOnlyList<Room>[] exits)
        {
            this.exits = exits;
            pending.Enqueue(entrance);
            visited.Add(entrance);
        }

        public Room Current { get; private set; }

        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            if (pending.Count == 0) return false;
            Current = pending.Dequeue();
            foreach (Room exit in exits[Current.Index])
                if (visited.Add(exit)) pending.Enqueue(exit);
            return true;
        }

        public void Reset() => throw new NotSupportedException();

        public void Dispose() { }
    }
}
