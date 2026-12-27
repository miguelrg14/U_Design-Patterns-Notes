using NUnit.Framework;

namespace DesignPatterns.D03_LiskovSubstitution
{
    public class LiskovSubstitutionTests
    {
        private static IMovable[] Movables() => new IMovable[] { new Scout(), new Wagon() };

        [Test]
        public void EveryMovable_AdvancesByTheRequestedAmount()
        {
            foreach (IMovable unit in Movables())
            {
                unit.Advance(3f);
                Assert.That(unit.Position, Is.EqualTo(3f));
                unit.Advance(100f);
                Assert.That(unit.Position, Is.EqualTo(Unit.TrackEnd));
            }
        }

        [Test]
        public void Patrol_ReachesGoal()
        {
            foreach (IMovable unit in Movables())
            {
                Assert.That(new Patrol().StepsToReach(unit, Unit.TrackEnd), Is.EqualTo(20));
                Assert.That(unit.Position, Is.EqualTo(Unit.TrackEnd));
            }
        }

        [Test]
        public void Naive_Turret_HitsTheStepLimit()
        {
            var turret = new NaiveTurret();

            Assert.That(new NaivePatrol().StepsToReach(turret, Unit.TrackEnd), Is.EqualTo(NaivePatrol.SafetyLimit));
            Assert.That(turret.Position, Is.EqualTo(0f));
        }
    }
}
