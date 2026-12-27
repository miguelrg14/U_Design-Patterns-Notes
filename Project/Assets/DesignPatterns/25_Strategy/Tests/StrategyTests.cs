using NUnit.Framework;

namespace DesignPatterns.D25_Strategy
{
    public class StrategyTests
    {
        private static Creep[] Creeps() => new[]
        {
            new Creep(1f, 0f, 90, 1f), new Creep(3f, 0f, 20, 2f), new Creep(4f, 0f, 50, 3f)
        };

        [Test]
        public void EachRule_PicksItsTarget()
        {
            var tower = new Tower(0f, 0f, 5f, new NearestFirst());
            Creep[] creeps = Creeps();

            Assert.That(tower.Targeting.Pick(tower, creeps), Is.SameAs(creeps[0]));
            Assert.That(new WeakestFirst().Pick(tower, creeps), Is.SameAs(creeps[1]));
            Assert.That(new FastestFirst().Pick(tower, creeps), Is.SameAs(creeps[2]));
            Assert.That(new NearestFirst().Pick(tower, new Creep[0]), Is.Null);
        }

        [Test]
        public void ChangingRule_KeepsKills()
        {
            var tower = new Tower(0f, 0f, 5f, new NearestFirst());
            tower.Shoot(new[] { new Creep(1f, 0f, 5, 1f) });

            tower.Targeting = new WeakestFirst();

            Assert.That(tower.Kills, Is.EqualTo(1));
            Assert.That(tower.Damage, Is.EqualTo(Tower.BaseDamage + 1));
        }

        [Test]
        public void Naive_ChangingRule_LosesKills()
        {
            NaiveTower tower = new NaiveNearestTower(0f, 0f, 5f);
            tower.Shoot(new[] { new Creep(1f, 0f, 5, 1f) });
            Assert.That(tower.Kills, Is.EqualTo(1));

            tower = new NaiveWeakestTower(tower.X, tower.Z, tower.Range);

            Assert.That(tower.Kills, Is.EqualTo(0));
        }
    }
}
