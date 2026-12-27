using System;
using System.Collections.Generic;
using System.Linq;

namespace DesignPatterns.D25_Strategy
{
    /// <summary>The rule is fixed by the class, so a new rule means a new tower.</summary>
    public abstract class NaiveTower
    {
        public readonly float X, Z, Range;

        protected NaiveTower(float x, float z, float range)
        {
            X = x;
            Z = z;
            Range = range;
        }

        public int Kills { get; private set; }
        public int Damage => Tower.BaseDamage + Kills;

        public float DistanceTo(Creep creep) => (float)Math.Sqrt((creep.X - X) * (creep.X - X) + (creep.Z - Z) * (creep.Z - Z));

        public Shot Shoot(IReadOnlyList<Creep> creeps)
        {
            List<Creep> inRange = creeps.Where(c => c.Health > 0 && DistanceTo(c) <= Range).ToList();
            if (inRange.Count == 0) return null;

            var shot = new Shot(Pick(inRange), Damage);
            shot.Target.Health -= shot.Damage;
            if (shot.Killed) Kills++;
            return shot;
        }

        protected abstract Creep Pick(List<Creep> inRange);
    }

    public sealed class NaiveNearestTower : NaiveTower
    {
        public NaiveNearestTower(float x, float z, float range) : base(x, z, range) { }

        protected override Creep Pick(List<Creep> inRange) => inRange.OrderBy(DistanceTo).First();
    }

    public sealed class NaiveWeakestTower : NaiveTower
    {
        public NaiveWeakestTower(float x, float z, float range) : base(x, z, range) { }

        protected override Creep Pick(List<Creep> inRange) => inRange.OrderBy(c => c.Health).First();
    }

    public sealed class NaiveFastestTower : NaiveTower
    {
        public NaiveFastestTower(float x, float z, float range) : base(x, z, range) { }

        protected override Creep Pick(List<Creep> inRange) => inRange.OrderByDescending(c => c.Speed).First();
    }
}
