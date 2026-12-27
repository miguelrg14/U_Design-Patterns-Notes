using NUnit.Framework;

namespace DesignPatterns.D21_Mediator
{
    public class MediatorTests
    {
        [Test]
        public void Lever_DuringAlarm_KeepsGateShut()
        {
            var room = new VaultDirector();
            room.Siren.Start();

            room.Lever.Pull();

            Assert.That(room.Gate.IsOpen, Is.False);
            Assert.That(room.Lamp.IsLit, Is.False);
        }

        [Test]
        public void StoppingTheSiren_AllowsTheLeverAgain()
        {
            var room = new VaultDirector();
            room.Siren.Start();
            room.Lever.Pull();
            room.Siren.Stop();

            room.Lever.Pull();

            Assert.That(room.Gate.IsOpen, Is.True);
            Assert.That(room.Lamp.IsLit, Is.True);
        }

        [Test]
        public void Naive_Lever_DuringAlarm_OpensGate()
        {
            var gate = new NaiveGate();
            var lever = new NaiveLever(gate, new NaiveLamp());
            new NaiveSiren(gate).Start();

            lever.Pull();

            Assert.That(gate.IsOpen, Is.True);
        }
    }
}
