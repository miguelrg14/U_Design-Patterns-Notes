using System.Collections.Generic;

namespace DesignPatterns.D06_FactoryMethod
{
    /// <summary>One class that spawns everything, with the wave algorithm copied for each creature.</summary>
    public sealed class NaiveSpawner
    {
        private readonly List<Enemy> goblins = new List<Enemy>();
        private readonly List<Enemy> skeletons = new List<Enemy>();
        private readonly List<Enemy> slimes = new List<Enemy>();
        private int goblinCount, skeletonCount, slimeCount;

        public IReadOnlyList<Enemy> Goblins => goblins;
        public IReadOnlyList<Enemy> Skeletons => skeletons;
        public IReadOnlyList<Enemy> Slimes => slimes;

        public IReadOnlyList<Enemy> SpawnGoblins(int count)
        {
            var wave = new List<Enemy>();
            for (int i = 0; i < count && goblins.Count < EnemyCamp.Cap; i++)
            {
                var enemy = new Goblin();
                enemy.Place(++goblinCount, goblins.Count);
                goblins.Add(enemy);
                wave.Add(enemy);
            }
            return wave;
        }

        public IReadOnlyList<Enemy> SpawnSkeletons(int count)
        {
            var wave = new List<Enemy>();
            // Copied from SpawnGoblins; the cap did not come along
            for (int i = 0; i < count; i++)
            {
                var enemy = new Skeleton();
                enemy.Place(++skeletonCount, skeletons.Count);
                skeletons.Add(enemy);
                wave.Add(enemy);
            }
            return wave;
        }

        public IReadOnlyList<Enemy> SpawnSlimes(int count)
        {
            var wave = new List<Enemy>();
            for (int i = 0; i < count && slimes.Count < EnemyCamp.Cap; i++)
            {
                var enemy = new Slime();
                enemy.Place(++slimeCount, slimes.Count);
                slimes.Add(enemy);
                wave.Add(enemy);
            }
            return wave;
        }

        public void ClearGoblins() => goblins.Clear();

        public void ClearSkeletons() => skeletons.Clear();

        public void ClearSlimes() => slimes.Clear();
    }
}
