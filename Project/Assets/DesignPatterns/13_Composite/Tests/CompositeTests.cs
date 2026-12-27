using NUnit.Framework;

namespace DesignPatterns.D13_Composite
{
    public class CompositeTests
    {
        private static Squad SquadOf(params IArmyNode[] members)
        {
            var squad = new Squad();
            foreach (IArmyNode member in members) squad.Add(member);
            return squad;
        }

        [Test]
        public void Advance_ReachesSoldiersAtAnyDepth()
        {
            var shallow = new Soldier(0f, 0f);
            var deep = new Soldier(1f, 0f);
            Squad army = SquadOf(shallow, SquadOf(SquadOf(SquadOf(deep))));

            army.Advance(2f);

            Assert.That(shallow.Z, Is.EqualTo(2f));
            Assert.That(deep.Z, Is.EqualTo(2f));
        }

        [Test]
        public void Count_SumsNestedSquads()
        {
            Squad medics = SquadOf(new Soldier(0f, 0f), new Soldier(1f, 0f));
            Squad army = SquadOf(new Soldier(2f, 0f), SquadOf(medics), new Squad());

            Assert.That(army.Count, Is.EqualTo(3));
        }

        [Test]
        public void Add_RefusesACycle()
        {
            var inner = new Squad();
            Squad middle = SquadOf(inner);
            Squad outer = SquadOf(middle);

            Assert.That(outer.Add(outer), Is.False);
            Assert.That(inner.Add(outer), Is.False);
            Assert.That(inner.Add(new Soldier(0f, 0f)), Is.True);
            Assert.That(outer.Count, Is.EqualTo(1));
        }

        [Test]
        public void Naive_NestedSquad_StaysBehind()
        {
            var medic = new Soldier(0f, 0f);
            var medics = new NaiveSquad();
            medics.Soldiers.Add(medic);
            var support = new NaiveSquad();
            support.Squads.Add(medics);
            var army = new NaiveArmy();
            army.Squads.Add(support);

            army.Advance(1f);

            Assert.That(medic.Z, Is.EqualTo(0f));
        }
    }
}
