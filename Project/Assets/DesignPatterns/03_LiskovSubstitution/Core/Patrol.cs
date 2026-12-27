using System;

namespace DesignPatterns.D03_LiskovSubstitution
{
    public sealed class Patrol
    {
        public const float StepLength = 1f;

        /// <summary>Walks the unit to the goal and counts the steps. The contract ends the loop.</summary>
        public int StepsToReach(IMovable unit, float goal)
        {
            goal = Math.Min(goal, Unit.TrackEnd);
            int steps = 0;
            while (unit.Position < goal)
            {
                unit.Advance(StepLength);
                steps++;
            }
            return steps;
        }
    }
}
