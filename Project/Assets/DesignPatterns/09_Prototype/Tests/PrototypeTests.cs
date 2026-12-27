using NUnit.Framework;

namespace DesignPatterns.D09_Prototype
{
    public class PrototypeTests
    {
        [Test]
        public void Clone_KeepsRuntimeType()
        {
            Slime original = new FireSlime(3, 5);
            original.Hit();
            Slime copy = original.Clone();

            Assert.That(copy, Is.InstanceOf<FireSlime>());
            Assert.That(((FireSlime)copy).Heat, Is.EqualTo(5));
            Assert.That(copy.Size, Is.EqualTo(original.Size));
            Assert.That(copy.Damage, Is.EqualTo(original.Damage));
        }

        [Test]
        public void Clone_DoesNotShareEffects()
        {
            var shelf = new SlimeShelf();
            var original = new Slime(3);
            shelf.Store("green", original);
            Slime copy = original.Clone();
            copy.AddEffect("poison");

            Assert.That(original.Effects.Count, Is.EqualTo(0));
            Assert.That(shelf.Spawn("green").Effects.Count, Is.EqualTo(0));
        }

        [Test]
        public void Naive_Copy_SharesEffectsAndLosesType()
        {
            var original = new NaiveFireSlime { Size = 3, Heat = 5 };
            original.Hit();
            NaiveSlime copy = new NaiveSplitter().Copy(original);
            copy.Effects.Add("poison");

            Assert.That(original.Effects.Count, Is.EqualTo(1));
            Assert.That(copy, Is.Not.InstanceOf<NaiveFireSlime>());
            Assert.That(copy.Damage, Is.LessThan(original.Damage));
        }
    }
}
