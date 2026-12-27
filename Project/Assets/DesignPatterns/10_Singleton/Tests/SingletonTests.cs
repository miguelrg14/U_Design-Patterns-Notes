using NUnit.Framework;

namespace DesignPatterns.D10_Singleton
{
    public class SingletonTests
    {
        [SetUp]
        public void SetUp() => VoicePool.Drop();

        [TearDown]
        public void TearDown() => VoicePool.Drop();

        [Test]
        public void Instance_IsAlwaysTheSameObject()
        {
            Assert.That(VoicePool.Instance, Is.SameAs(VoicePool.Instance));
        }

        [Test]
        public void TryPlay_RefusesTheNinthVoice()
        {
            var emitter = new Emitter("drum");
            for (int i = 0; i < VoicePool.Capacity; i++) Assert.That(emitter.Play(), Is.True);

            Assert.That(new Emitter("bell").Play(), Is.False);
            Assert.That(VoicePool.Instance.InUse, Is.EqualTo(VoicePool.Capacity));
        }

        [Test]
        public void Naive_FourEmitters_ExceedCapacity()
        {
            int voices = 0;
            for (int e = 0; e < 4; e++)
            {
                var emitter = new NaiveEmitter("drum");
                for (int i = 0; i < 10; i++) emitter.Play();
                voices += emitter.InUse;
            }

            Assert.That(voices, Is.EqualTo(32));
        }
    }
}
