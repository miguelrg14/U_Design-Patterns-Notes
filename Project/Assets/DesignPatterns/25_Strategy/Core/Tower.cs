using System;
using System.Collections.Generic;

namespace DesignPatterns.D25_Strategy
{
    /// <summary>Context: keeps range, damage and experience; asks its strategy whom to shoot.</summary>
    public sealed class Tower
    {
        public const int BaseDamage = 10;

        public readonly float X, Z, Range;

        public Tower(float x, float z, float range, ITargeting targeting)
        {
            X = x;
            Z = z;
            Range = range;
            Targeting = targeting;
        }

        public ITargeting Targeting { get; set; }
        public int Kills { get; private set; }
        public int Damage => BaseDamage + Kills;

        public float DistanceTo(Creep creep) => (float)Math.Sqrt((creep.X - X) * (creep.X - X) + (creep.Z - Z) * (creep.Z - Z));

        public Shot Shoot(IReadOnlyList<Creep> creeps)
        {
            var inRange = new List<Creep>();
            foreach (Creep creep in creeps)
                if (creep.Health > 0 && DistanceTo(creep) <= Range) inRange.Add(creep);

            Creep target = Targeting.Pick(this, inRange);
            if (target == null) return null;

            var shot = new Shot(target, Damage);
            target.Health -= shot.Damage;
            if (shot.Killed) Kills++;
            return shot;
        }
    }
}
