namespace DesignPatterns.D24_State
{
    /// <summary>Looks where the thief was last seen, then gives up.</summary>
    public sealed class Searching : GuardState
    {
        public const float Seconds = 3f;

        private float left;

        public override float Speed => 2.2f;
        public override GuardGoal Goal => GuardGoal.LastSeen;

        public override void Enter() => left = Seconds;

        public override void Tick(Guard guard, float dt, bool seesThief)
        {
            left -= dt;
            if (seesThief) guard.ChangeState(new Chasing());
            else if (left <= 0f) guard.ChangeState(new Patrolling());
        }
    }
}
