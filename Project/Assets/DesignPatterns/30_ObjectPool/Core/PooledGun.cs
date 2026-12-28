namespace DesignPatterns.D30_ObjectPool
{
    /// <summary>Rents a bullet for each shot and returns it when it dies.</summary>
    public sealed class PooledGun : Gun
    {
        public BulletPool Pool { get; }

        public PooledGun(BulletPool pool)
        {
            Pool = pool;
        }

        protected override bool TryTake(out Bullet bullet) => Pool.TryRent(out bullet);

        protected override void Retire(Bullet bullet) => Pool.Return(bullet);
    }
}
