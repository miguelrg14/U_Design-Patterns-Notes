using System;
using System.Collections.Generic;

namespace DesignPatterns.D31_Component
{
    /// <summary>The three zones in order, and how far one robot got.</summary>
    public sealed class CourseRun
    {
        private static readonly Zone[] zones = { Zone.Pond, Zone.Chasm, Zone.Tunnel };

        public static IReadOnlyList<Zone> Zones => zones;

        public int Crossed { get; private set; }
        public bool Finished => Crossed == Zones.Count;
        public Zone Next => Zones[Crossed];

        // The question is asked zone by zone, so a robot may change on the way
        public bool Step(Func<Zone, bool> handles)
        {
            if (Finished || !handles(Next)) return false;
            Crossed++;
            return true;
        }
    }
}
