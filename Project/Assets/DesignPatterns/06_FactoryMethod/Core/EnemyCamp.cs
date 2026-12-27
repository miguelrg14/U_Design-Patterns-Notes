using System.Collections.Generic;

namespace DesignPatterns.D06_FactoryMethod
{
    /// <summary>Creator: owns the wave rules and leaves only the choice of creature to each camp.</summary>
    public abstract class EnemyCamp
    {
        public const int Cap = 6;

        private readonly List<Enemy> alive = new List<Enemy>();
        private int spawned;

        public IReadOnlyList<Enemy> Alive => alive;

        public IReadOnlyList<Enemy> SpawnWave(int count)
        {
            var wave = new List<Enemy>();
            for (int i = 0; i < count && alive.Count < Cap; i++)
            {
                Enemy enemy = CreateEnemy();
                enemy.Place(++spawned, alive.Count);
                alive.Add(enemy);
                wave.Add(enemy);
            }
            return wave;
        }

        public void Clear() => alive.Clear();

        protected abstract Enemy CreateEnemy();
    }
}
