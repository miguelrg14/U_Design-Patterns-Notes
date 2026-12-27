namespace DesignPatterns.D24_State
{
    public sealed class Patrolling : GuardState
    {
        public override float Speed => 1.8f;
        public override GuardGoal Goal => GuardGoal.Waypoint;

        public override void Tick(Guard guard, float dt, bool seesThief)
        {
            if (seesThief) guard.ChangeState(new Chasing());
        }
    }
}
