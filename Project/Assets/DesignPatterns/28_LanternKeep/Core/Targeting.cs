using System.Collections.Generic;

namespace DesignPatterns.D28_LanternKeep
{
    /// <summary>Strategy: which of the enemies in range a tower shoots.</summary>
    public interface ITargeting
    {
        /// <summary>The list is never empty.</summary>
        Enemy Choose(IReadOnlyList<Enemy> inRange);
    }

    public sealed class ClosestToLantern : ITargeting
    {
        public Enemy Choose(IReadOnlyList<Enemy> inRange)
        {
            Enemy best = inRange[0];
            foreach (Enemy enemy in inRange)
                if (enemy.Position < best.Position) best = enemy;
            return best;
        }
    }

    public sealed class LowestHealth : ITargeting
    {
        public Enemy Choose(IReadOnlyList<Enemy> inRange)
        {
            Enemy best = inRange[0];
            foreach (Enemy enemy in inRange)
                if (enemy.Health < best.Health || enemy.Health == best.Health && enemy.Position < best.Position) best = enemy;
            return best;
        }
    }
}
