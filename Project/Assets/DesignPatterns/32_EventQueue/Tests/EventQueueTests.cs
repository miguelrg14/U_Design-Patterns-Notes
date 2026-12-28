using NUnit.Framework;

namespace DesignPatterns.D32_EventQueue
{
    public class EventQueueTests
    {
        [Test]
        public void Post_CostsNothingUntilPump_AndPumpKeepsTheBudget()
        {
            var card = new SoundCard();
            var queue = new AudioQueue(card, 8);
            queue.Post(new SoundRequest(Sound.Blast, 1f));
            queue.Post(new SoundRequest(Sound.Glass, 1f));
            queue.Post(new SoundRequest(Sound.Siren, 1f));
            Assert.That(card.FrameCost, Is.Zero);

            queue.Pump(11);

            Assert.That(card.FrameCost, Is.EqualTo(8));
            Assert.That(queue.Count, Is.EqualTo(1));
        }

        [Test]
        public void Pump_JoinsTheSameSound_KeepsTheLoudestAndTheOrder()
        {
            var card = new SoundCard();
            var queue = new AudioQueue(card, 8);
            queue.Post(new SoundRequest(Sound.Glass, 0.3f));
            queue.Post(new SoundRequest(Sound.Blast, 0.5f));
            queue.Post(new SoundRequest(Sound.Glass, 0.9f));
            queue.Post(new SoundRequest(Sound.Siren, 0.4f));

            queue.Pump(100);

            Assert.That(card.Started.Count, Is.EqualTo(3));
            Assert.That(card.Started[0].Sound, Is.EqualTo(Sound.Glass));
            Assert.That(card.Started[0].Volume, Is.EqualTo(0.9f));
            Assert.That(card.Started[1].Sound, Is.EqualTo(Sound.Blast));
            Assert.That(card.Started[2].Sound, Is.EqualTo(Sound.Siren));
        }

        [Test]
        public void FullRing_RefusesAndCounts()
        {
            var queue = new AudioQueue(new SoundCard(), 2);
            queue.Post(new SoundRequest(Sound.Blast, 1f));
            queue.Post(new SoundRequest(Sound.Blast, 1f));

            Assert.That(queue.Post(new SoundRequest(Sound.Glass, 1f)), Is.False);
            Assert.That(queue.Refused, Is.EqualTo(1));
            Assert.That(queue.Count, Is.EqualTo(2));
        }

        [Test]
        public void Ring_WrapsAround()
        {
            var card = new SoundCard();
            var queue = new AudioQueue(card, 3);
            var order = new[] { Sound.Blast, Sound.Glass, Sound.Siren };
            queue.Post(new SoundRequest(order[0], 1f));
            queue.Post(new SoundRequest(order[1], 1f));
            for (int i = 2; i < 10; i++)
            {
                queue.Post(new SoundRequest(order[i % 3], 1f));
                card.BeginFrame();
                queue.Pump(SoundCard.LoadMilliseconds);
                Assert.That(card.Started[0].Sound, Is.EqualTo(order[(i - 2) % 3]));
            }
            Assert.That(queue.Count, Is.EqualTo(2));
            Assert.That(queue.Refused, Is.Zero);
        }

        [Test]
        public void Naive_CostAndVoicesGrowWithTheExplosions()
        {
            var card = new SoundCard();
            var audio = new NaiveAudio(card);

            for (int i = 0; i < 8; i++) audio.Play(new SoundRequest(Sound.Blast, 1f));

            Assert.That(card.FrameCost, Is.EqualTo(32));
            Assert.That(card.Voices(Sound.Blast), Is.EqualTo(8));
        }
    }
}
