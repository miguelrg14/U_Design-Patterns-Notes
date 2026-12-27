using System.Collections.Generic;

namespace DesignPatterns.D13_Composite
{
    /// <summary>Treats soldiers and squads as different things, with one loop per level.</summary>
    public sealed class NaiveArmy
    {
        public readonly List<Soldier> Soldiers = new List<Soldier>();
        public readonly List<NaiveSquad> Squads = new List<NaiveSquad>();

        public void Advance(float metres)
        {
            foreach (Soldier soldier in Soldiers) soldier.Advance(metres);
            foreach (NaiveSquad squad in Squads) AdvanceSquad(squad, metres);
        }

        // Stops here: a squad inside a squad is never visited
        public void AdvanceSquad(NaiveSquad squad, float metres)
        {
            foreach (Soldier s in squad.Soldiers) s.Advance(metres);
        }
    }
}
