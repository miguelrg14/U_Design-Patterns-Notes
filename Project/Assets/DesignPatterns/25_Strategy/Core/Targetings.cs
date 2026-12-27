using System.Collections.Generic;
using System.Linq;

namespace DesignPatterns.D25_Strategy
{
    public sealed class NearestFirst : ITargeting
    {
        public Creep Pick(Tower tower, IReadOnlyList<Creep> inRange) =>
            inRange.OrderBy(tower.DistanceTo).FirstOrDefault();
    }

    public sealed class WeakestFirst : ITargeting
    {
        public Creep Pick(Tower tower, IReadOnlyList<Creep> inRange) =>
            inRange.OrderBy(creep => creep.Health).FirstOrDefault();
    }

    public sealed class FastestFirst : ITargeting
    {
        public Creep Pick(Tower tower, IReadOnlyList<Creep> inRange) =>
            inRange.OrderByDescending(creep => creep.Speed).FirstOrDefault();
    }
}
