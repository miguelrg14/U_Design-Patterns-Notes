namespace DesignPatterns.D12_Bridge
{
    /// <summary>Implementor: what happens to one cell.</summary>
    public interface IElement
    {
        CellEffect Touch(Cell cell);
    }
}
