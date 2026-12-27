using NUnit.Framework;

namespace DesignPatterns.D05_DependencyInversion
{
    public class DependencyInversionTests
    {
        private sealed class FakeSensor : ITargetSensor
        {
            public Intruder Seen;

            public bool Detects(Intruder intruder) => intruder == Seen;
        }

        private static Intruder[] Six() => new[]
        {
            new Intruder(8), new Intruder(6), new Intruder(1), new Intruder(7), new Intruder(9), new Intruder(5)
        };

        [Test]
        public void Tower_WorksWithAFakeSensor()
        {
            Intruder[] intruders = Six();
            Report report = new Watchtower(new FakeSensor { Seen = intruders[2] }).Scan(intruders);

            Assert.That(report.Detected.Count, Is.EqualTo(1));
            Assert.That(report.Detected[0], Is.SameAs(intruders[2]));
            Assert.That(report.Missed, Is.EqualTo(5));
        }

        [Test]
        public void Tower_InFog_UsesTheSensorItWasGiven()
        {
            Assert.That(new Watchtower(new RadarSensor { Fog = true }).Scan(Six()).Missed, Is.EqualTo(6));
            Assert.That(new Watchtower(new SoundSensor(4)).Scan(Six()).Missed, Is.EqualTo(1));
        }

        [Test]
        public void Naive_InFog_MissesEveryone()
        {
            var tower = new NaiveWatchtower { Fog = true };

            Assert.That(tower.Scan(Six()).Missed, Is.EqualTo(6));
        }
    }
}
