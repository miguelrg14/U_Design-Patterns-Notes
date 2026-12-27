namespace DesignPatterns.D23_Observer
{
    /// <summary>What the boss tells its observers.</summary>
    public readonly struct HealthChange
    {
        public readonly int Previous, Current;

        public HealthChange(int previous, int current)
        {
            Previous = previous;
            Current = current;
        }
    }
}
