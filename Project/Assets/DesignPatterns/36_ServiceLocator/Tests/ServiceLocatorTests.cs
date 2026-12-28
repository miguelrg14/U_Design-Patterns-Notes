using System.Collections.Generic;
using NUnit.Framework;

namespace DesignPatterns.D36_ServiceLocator
{
    public class ServiceLocatorTests
    {
        [SetUp]
        public void SetUp() => Services.Reset();

        [TearDown]
        public void TearDown() => Services.Reset();

        [Test]
        public void Default_IsSilent_AndDoesNotThrow()
        {
            Assert.That(Services.Sound, Is.InstanceOf<SilentSound>());
            Assert.DoesNotThrow(() => new Door().Open());
        }

        [Test]
        public void Provide_ChangesCallersThatAlreadyExist()
        {
            var door = new Door();
            var chest = new Chest();
            var bell = new Bell();
            var speaker = new SpeakerSound();

            Services.Provide(speaker);
            door.Open();
            chest.Open();
            bell.Ring();
            Services.Provide(new SilentSound());
            door.Open();

            Assert.That(speaker.Played, Is.EqualTo(new[] { "door", "chest", "bell" }));
        }

        [Test]
        public void ProvideNull_GivesSilence()
        {
            Services.Provide(new SpeakerSound());
            Services.Provide(null);

            Assert.That(Services.Sound, Is.InstanceOf<SilentSound>());
        }

        [Test]
        public void LoggedSound_RecordsAndPassesOn()
        {
            var speaker = new SpeakerSound();
            var log = new List<string>();
            Services.Provide(new LoggedSound(speaker, log));

            new Bell().Ring();

            Assert.That(log, Is.EqualTo(new[] { "bell" }));
            Assert.That(speaker.Played, Is.EqualTo(new[] { "bell" }));
        }

        [Test]
        public void Naive_MutingOneSpeaker_LeavesTheOthersSounding()
        {
            var door = new NaiveDoor();
            var chest = new NaiveChest();
            var bell = new NaiveBell();
            bell.Speaker.Muted = true;

            door.Open();
            chest.Open();
            bell.Ring();

            Assert.That(bell.Speaker.Played, Is.Empty);
            Assert.That(door.Speaker.Played.Count + chest.Speaker.Played.Count, Is.EqualTo(2));
        }
    }
}
