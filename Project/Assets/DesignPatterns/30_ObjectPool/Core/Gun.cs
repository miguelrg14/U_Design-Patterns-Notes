using System.Collections.Generic;

namespace DesignPatterns.D30_ObjectPool
{
    /// <summary>Flight of the bullets, the same for both guns. They differ in where a bullet comes from and goes.</summary>
    public abstract class Gun
    {
        private readonly List<Bullet> live = new List<Bullet>();

        public IReadOnlyList<Bullet> Live => live;
        public int Fired { get; private set; }
        public int Skipped { get; private set; }

        public bool Fire(float x, float y, float z, float velocityX, float velocityY, float velocityZ)
        {
            if (!TryTake(out Bullet bullet))
            {
                Skipped++;
                return false;
            }
            bullet.Launch(x, y, z, velocityX, velocityY, velocityZ);
            live.Add(bullet);
            Fired++;
            return true;
        }

        public void Advance(float seconds)
        {
            for (int i = live.Count - 1; i >= 0; i--)
            {
                Bullet bullet = live[i];
                if (bullet.Advance(seconds)) continue;
                live.RemoveAt(i);
                Retire(bullet);
            }
        }

        protected abstract bool TryTake(out Bullet bullet);
        protected abstract void Retire(Bullet bullet);
    }
}
