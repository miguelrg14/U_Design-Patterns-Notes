namespace DesignPatterns.D22_Memento
{
    /// <summary>All that the outside world may know about a saved state.</summary>
    public interface IHeroMemento
    {
        string Label { get; }
    }
}
