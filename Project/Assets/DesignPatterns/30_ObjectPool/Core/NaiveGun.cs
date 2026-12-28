namespace DesignPatterns.D30_ObjectPool
{
    /// <summary>A new bullet for every shot; a dead one is left to the garbage collector.</summary>
    public sealed class NaiveGun : Gun
    {
        public int Created { get; private set; }
        public int Dead { get; private set; }

        protected override bool TryTake(out Bullet bullet)
        {
            bullet = new Bullet();
            Created++;
            return true;
        }

        protected override void Retire(Bullet bullet) => Dead++;
    }
}
