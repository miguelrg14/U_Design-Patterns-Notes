using NUnit.Framework;

namespace DesignPatterns.D04_InterfaceSegregation
{
    public class InterfaceSegregationTests
    {
        private static INaiveProp[] NaiveProps() =>
            new INaiveProp[] { new NaiveChest(), new NaiveTorch(), new NaiveDoor(), new NaiveStatue() };

        [Test]
        public void Ignite_CallsOnlyIgnitableProps()
        {
            var torch = new Torch();
            var door = new WoodenDoor();
            CastReport report = new SpellCaster().IgniteAll(new object[] { new Chest(), torch, door, new Statue() });

            Assert.That(report.Calls, Is.EqualTo(2));
            Assert.That(report.Failed.Count, Is.EqualTo(0));
            Assert.That(torch.IsLit && door.IsLit, Is.True);
        }

        [Test]
        public void Naive_Ignite_FailsOnTwoProps()
        {
            CastReport report = new NaiveSpellCaster().IgniteAll(NaiveProps());

            Assert.That(report.Calls, Is.EqualTo(4));
            Assert.That(report.Failed.Count, Is.EqualTo(2));
        }

        [Test]
        public void Naive_Props_CarryFiveStubs()
        {
            var caster = new NaiveSpellCaster();
            INaiveProp[] props = NaiveProps();
            int stubs = caster.OpenAll(props).Failed.Count + caster.IgniteAll(props).Failed.Count
                + caster.BreakAll(props).Failed.Count;

            Assert.That(stubs, Is.EqualTo(5));
        }
    }
}
