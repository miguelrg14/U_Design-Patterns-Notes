namespace DesignPatterns.D34_DoubleBuffer
{
    /// <summary>Reads and writes one array, so a step sees its own changes.</summary>
    public sealed class NaiveFireField : IFireField
    {
        private readonly Cell[] cells;
        private readonly int size;

        public NaiveFireField(int size)
        {
            this.size = size;
            cells = new Cell[size * size];
        }

        public Cell this[int index]
        {
            get => cells[index];
            set => cells[index] = value;
        }

        public void Step()
        {
            for (int i = 0; i < cells.Length; i++)
                cells[i] = FireRules.Next(cells, size, i);
        }
    }
}
