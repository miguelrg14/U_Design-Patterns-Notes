using System;
using NUnit.Framework;

namespace DesignPatterns.D30_ObjectPool
{
    public class ObjectPoolTests
    {
        private static void Shoot(Gun gun, int shots)
        {
            for (int i = 0; i < shots; i++)
            {
                gun.Fire(0f, 1f, 0f, 1f, 5f, 0f);
                gun.Advance(0.05f);
            }
        }

        [Test]
        public void Pooled_CreatedNeverExceedsCapacity()
        {
            var gun = new PooledGun(new BulletPool(40));
            Shoot(gun, 1000);

            Assert.That(gun.Fired, Is.EqualTo(1000));
            Assert.That(gun.Pool.Created, Is.EqualTo(40));
            Assert.That(gun.Pool.InUse + gun.Pool.Free, Is.EqualTo(40));
        }

        [Test]
        public void RentedBullet_HasNothingOfItsLastFlight()
        {
            var pool = new BulletPool(1);
            pool.TryRent(out Bullet first);
            first.Launch(0f, 1f, 0f, 1f, 5f, 2f);
            while (first.Advance(0.1f)) { }
            pool.Return(first);

            pool.TryRent(out Bullet again);
            again.Launch(3f, 4f, 5f, 0f, 0f, 0f);

            Assert.That(again, Is.SameAs(first));
            Assert.That(again.Life, Is.EqualTo(Bullet.LifeSeconds));
            Assert.That(again.TrailCount, Is.Zero);
            Assert.That(again.Trail, Is.All.Zero);
            Assert.That(new[] { again.X, again.Y, again.Z }, Is.EqualTo(new[] { 3f, 4f, 5f }));
            Assert.That(new[] { again.VelocityX, again.VelocityY, again.VelocityZ }, Is.All.Zero);
        }

        [Test]
        public void EmptyPool_SkipsTheShot()
        {
            var gun = new PooledGun(new BulletPool(1));

            Assert.That(gun.Fire(0f, 0f, 0f, 0f, 0f, 0f), Is.True);
            Assert.That(gun.Fire(0f, 0f, 0f, 0f, 0f, 0f), Is.False);
            Assert.That(gun.Skipped, Is.EqualTo(1));
            Assert.That(gun.Pool.TryRent(out Bullet none), Is.False);
            Assert.That(none, Is.Null);
        }

        [Test]
        public void DoubleReturn_Throws()
        {
            var pool = new BulletPool(2);
            pool.TryRent(out Bullet bullet);
            pool.Return(bullet);

            Assert.Throws<InvalidOperationException>(() => pool.Return(bullet));
            Assert.That(pool.Free, Is.EqualTo(2));
        }

        [Test]
        public void Naive_CreatesOneBulletPerShot()
        {
            var gun = new NaiveGun();
            Shoot(gun, 1000);

            Assert.That(gun.Created, Is.EqualTo(1000));
            Assert.That(gun.Dead, Is.EqualTo(1000 - gun.Live.Count));
        }
    }
}
