namespace DesignPatterns.D13_Composite
{
    /// <summary>Anything that takes orders, one soldier or a whole tree of squads.</summary>
    public interface IArmyNode
    {
        int Count { get; }
        void Advance(float metres);
    }
}
