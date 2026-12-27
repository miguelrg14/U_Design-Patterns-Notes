namespace DesignPatterns.D12_Bridge
{
    public readonly struct Cell
    {
        public readonly int X, Z;

        public Cell(int x, int z)
        {
            X = x;
            Z = z;
        }

        public Cell Offset(int x, int z) => new Cell(X + x, Z + z);
    }
}
