namespace DesignPatterns.D08_Builder
{
    /// <summary>The building steps. Each product has its own builder and its own Build().</summary>
    public interface IShipBuilder
    {
        void Reset();
        void AddHull(int size);
        void AddEngines(int count);
        void AddGuns(int count);
        void AddCargo(int count);
    }
}
