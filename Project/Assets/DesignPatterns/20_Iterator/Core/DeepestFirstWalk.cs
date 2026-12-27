using System;
using System.Collections;
using System.Collections.Generic;

namespace DesignPatterns.D20_Iterator
{
    /// <summary>Depth-first: follows one corridor to its end before turning back.</summary>
    public sealed class DeepestFirstWalk : IEnumerator<Room>
    {
        private readonly IReadOnlyList<Room>[] exits;
        private readonly Stack<Room> pending = new Stack<Room>();
        private readonly HashSet<Room> visited = new HashSet<Room>();

        internal DeepestFirstWalk(Room entrance, IReadOnlyList<Room>[] exits)
        {
            this.exits = exits;
            pending.Push(entrance);
        }

        public Room Current { get; private set; }

        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            while (pending.Count > 0)
            {
                Room room = pending.Pop();
                if (!visited.Add(room)) continue;
                IReadOnlyList<Room> next = exits[room.Index];
                // Pushed backwards so that the first exit is taken first
                for (int i = next.Count - 1; i >= 0; i--)
                    if (!visited.Contains(next[i])) pending.Push(next[i]);
                Current = room;
                return true;
            }
            return false;
        }

        public void Reset() => throw new NotSupportedException();

        public void Dispose() { }
    }
}
