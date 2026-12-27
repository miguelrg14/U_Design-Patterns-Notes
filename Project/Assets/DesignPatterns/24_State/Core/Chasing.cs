namespace DesignPatterns.D24_State
{
    public sealed class Chasing : GuardState
    {
        public override float Speed => 3.2f;
        public override GuardGoal Goal => GuardGoal.Thief;

        public override void Tick(Guard guard, float dt, bool seesThief)
        {
            if (!seesThief) guard.ChangeState(new Searching());
        }
    }
}
