using System;

namespace DesignPatterns.D24_State
{
    /// <summary>Context: forwards everything to its current state.</summary>
    public sealed class Guard
    {
        public event Action<GuardState> StateChanged;

        public GuardState State { get; private set; } = new Patrolling();
        public float Speed => State.Speed;
        public GuardGoal Goal => State.Goal;

        public void Tick(float dt, bool seesThief) => State.Tick(this, dt, seesThief);

        internal void ChangeState(GuardState next)
        {
            State = next;
            next.Enter();
            StateChanged?.Invoke(next);
        }
    }
}
