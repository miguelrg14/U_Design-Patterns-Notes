using System;
using NUnit.Framework;

namespace DesignPatterns.D22_Memento
{
    public class MementoTests
    {
        [Test]
        public void Restore_BringsBackPrivateState()
        {
            var hero = new Hero();
            var keeper = new CheckpointKeeper();
            keeper.Save(hero);
            hero.Fight();
            hero.Fight();

            Assert.That(keeper.RestoreLast(hero), Is.True);
            Assert.That(hero.Health, Is.EqualTo(100));
            Assert.That(hero.Stamina, Is.EqualTo(80));
            Assert.That(hero.Position, Is.EqualTo(0));
        }

        [Test]
        public void LaterChanges_DoNotAlterTheMemento()
        {
            var hero = new Hero();
            IHeroMemento memento = hero.Save();
            string label = memento.Label;
            hero.Fight();

            Assert.That(memento.Label, Is.EqualTo(label));
            hero.Restore(memento);
            Assert.That(hero.Stamina, Is.EqualTo(80));
        }

        [Test]
        public void Restore_RejectsAForeignMemento()
        {
            IHeroMemento other = new Hero().Save();

            Assert.That(() => new Hero().Restore(other), Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        public void Naive_Restore_MixesTwoStates()
        {
            var hero = new NaiveHero();
            var checkpoint = new NaiveCheckpoint();
            checkpoint.Save(hero);
            hero.Fight();
            hero.Fight();
            checkpoint.RestoreLast(hero);

            Assert.That(hero.Health, Is.EqualTo(100));
            Assert.That(hero.Stamina, Is.EqualTo(10));
        }
    }
}
