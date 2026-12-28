using System;
using System.Collections.Generic;

namespace DesignPatterns.D30_ObjectPool
{
    /// <summary>A fixed number of bullets, all created up front and lent one user at a time.</summary>
    public sealed class BulletPool
    {
        private readonly Bullet[] all;
        private readonly Stack<Bullet> free = new Stack<Bullet>();
        private readonly HashSet<Bullet> rented = new HashSet<Bullet>();

        public BulletPool(int capacity)
        {
            all = new Bullet[capacity];
            for (int i = capacity - 1; i >= 0; i--) free.Push(all[i] = new Bullet());
        }

        public int Created => all.Length;
        public int InUse => rented.Count;
        public int Free => free.Count;

        public bool IsFree(int slot) => !rented.Contains(all[slot]);

        public bool TryRent(out Bullet bullet)
        {
            if (free.Count == 0)
            {
                bullet = null;
                return false;
            }
            bullet = free.Pop();
            rented.Add(bullet);
            return true;
        }

        public void Return(Bullet bullet)
        {
            // A second return would lend the same bullet to two users
            if (!rented.Remove(bullet)) throw new InvalidOperationException("This bullet is not rented.");
            free.Push(bullet);
        }
    }
}
