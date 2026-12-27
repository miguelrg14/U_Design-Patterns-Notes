namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>One square of the board. Column 0 is the one next to the lantern.</summary>
    public readonly struct Cell
    {
        public const int Lanes = 3;
        public const int Columns = 8;

        public readonly int Lane, Column;

        public Cell(int lane, int column)
        {
            Lane = lane;
            Column = column;
        }

        /// <summary>Distance of the middle of the cell from the lantern, in cells.</summary>
        public float Position => Column + 0.5f;

        public bool OnBoard => Lane >= 0 && Lane < Lanes && Column >= 0 && Column < Columns;

        public bool Is(Cell other) => Lane == other.Lane && Column == other.Column;
    }
}
