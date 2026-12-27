namespace DesignPatterns.D24_State
{
    /// <summary>One behaviour of the guard, including when to leave it.</summary>
    public abstract class GuardState
    {
        public abstract float Speed { get; }
        public abstract GuardGoal Goal { get; }

        public virtual void Enter() { }

        public abstract void Tick(Guard guard, float dt, bool seesThief);
    }
}
