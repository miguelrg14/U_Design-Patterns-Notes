using System.Collections.Generic;

namespace DesignPatterns.D34_DoubleBuffer
{
    /// <summary>Reads the current array, writes the next one, then swaps them.</summary>
    public sealed class FireField : IFireField
    {
        private readonly int size;
        private Cell[] current, next;

        public FireField(int size)
        {
            this.size = size;
            current = new Cell[size * size];
            next = new Cell[size * size];
        }

        public IReadOnlyList<Cell> Current => current;

        /// <summary>After a step it still holds the step before: all of it is written again.</summary>
        public IReadOnlyList<Cell> Next => next;

        public Cell this[int index]
        {
            get => current[index];
            set => current[index] = value;
        }

        public void Step()
        {
            for (int i = 0; i < next.Length; i++)
                next[i] = FireRules.Next(current, size, i);
            (current, next) = (next, current);
        }
    }
}
