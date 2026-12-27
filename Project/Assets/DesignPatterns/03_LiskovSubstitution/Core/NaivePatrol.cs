namespace DesignPatterns.D03_LiskovSubstitution
{
    public sealed class NaivePatrol
    {
        public const int SafetyLimit = 200;

        public int StepsToReach(NaiveWalker unit, float goal)
        {
            int steps = 0;
            // The limit was added after the game froze
            while (unit.Position < goal && steps < SafetyLimit)
            {
                unit.Advance(Patrol.StepLength);
                steps++;
            }
            return steps;
        }
    }
}
