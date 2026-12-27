using NUnit.Framework;

namespace DesignPatterns.D24_State
{
    public class StateTests
    {
        [Test]
        public void LosingTheThief_StartsASearch()
        {
            var guard = new Guard();
            guard.Tick(0.1f, true);
            guard.Tick(0.1f, false);

            Assert.That(guard.State, Is.InstanceOf<Searching>());
            Assert.That(guard.Goal, Is.EqualTo(GuardGoal.LastSeen));
        }

        [Test]
        public void SearchTimeout_ReturnsToPatrol()
        {
            var guard = new Guard();
            guard.Tick(0.1f, true);
            guard.Tick(0.1f, false);
            guard.Tick(Searching.Seconds, false);

            Assert.That(guard.State, Is.InstanceOf<Patrolling>());
        }

        [Test]
        public void Naive_SeeLoseSee_LeavesTwoFlagsOn()
        {
            var guard = new NaiveGuard();
            guard.Tick(0.1f, true);
            guard.Tick(0.1f, false);
            guard.Tick(0.1f, true);

            Assert.That(guard.ActiveFlags, Is.EqualTo(2));
        }
    }
}
