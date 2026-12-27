using System.Collections.Generic;

namespace DesignPatterns.D13_Composite
{
    public sealed class NaiveSquad
    {
        public readonly List<Soldier> Soldiers = new List<Soldier>();
        public readonly List<NaiveSquad> Squads = new List<NaiveSquad>();
    }
}
