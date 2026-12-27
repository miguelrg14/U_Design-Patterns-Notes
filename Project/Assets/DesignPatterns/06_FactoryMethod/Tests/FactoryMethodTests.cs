using NUnit.Framework;

namespace DesignPatterns.D06_FactoryMethod
{
    public class FactoryMethodTests
    {
        private static EnemyCamp[] Camps() => new EnemyCamp[] { new GoblinCamp(), new SkeletonCrypt(), new SlimePit() };

        [Test]
        public void SpawnWave_RespectsCap_InEveryCamp()
        {
            foreach (EnemyCamp camp in Camps())
            {
                Assert.That(camp.SpawnWave(5).Count, Is.EqualTo(5));
                Assert.That(camp.SpawnWave(5).Count, Is.EqualTo(1));
                Assert.That(camp.Alive.Count, Is.EqualTo(EnemyCamp.Cap));
            }
        }

        [Test]
        public void EachCamp_CreatesItsOwnEnemyType()
        {
            Assert.That(new GoblinCamp().SpawnWave(1)[0], Is.InstanceOf<Goblin>());
            Assert.That(new SkeletonCrypt().SpawnWave(1)[0], Is.InstanceOf<Skeleton>());
            Assert.That(new SlimePit().SpawnWave(1)[0], Is.InstanceOf<Slime>());
        }

        [Test]
        public void Naive_Skeletons_IgnoreTheCap()
        {
            var spawner = new NaiveSpawner();
            spawner.SpawnSkeletons(5);
            spawner.SpawnSkeletons(5);

            Assert.That(spawner.Skeletons.Count, Is.EqualTo(10));
        }
    }
}
