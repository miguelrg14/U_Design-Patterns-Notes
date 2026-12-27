namespace DesignPatterns.D12_Bridge
{
    public sealed class Fire : IElement
    {
        public CellEffect Touch(Cell cell) => new CellEffect(cell, Effect.Burn);
    }

    public sealed class Ice : IElement
    {
        public CellEffect Touch(Cell cell) => new CellEffect(cell, Effect.Freeze);
    }

    public sealed class Storm : IElement
    {
        public CellEffect Touch(Cell cell) => new CellEffect(cell, Effect.Shock);
    }
}
