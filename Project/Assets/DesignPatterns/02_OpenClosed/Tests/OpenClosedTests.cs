using NUnit.Framework;

namespace DesignPatterns.D02_OpenClosed
{
    public class OpenClosedTests
    {
        [Test]
        public void Hit_EqualsPreview_ForEveryShape()
        {
            var attack = new AreaAttack();
            foreach (IAreaShape shape in new IAreaShape[] { new SquareArea(1), new CrossArea(2), new RingArea(2) })
            {
                Assert.That(attack.Hit(shape).Count, Is.GreaterThan(0));
                Assert.That(attack.Hit(shape), Is.EqualTo(attack.Preview(shape)));
            }
        }

        [Test]
        public void Ring_CoversSixteenCellsAtRadiusTwo()
        {
            Assert.That(new AreaAttack().Hit(new RingArea(2)).Count, Is.EqualTo(16));
        }

        [Test]
        public void Naive_Ring_PreviewsButNeverHits()
        {
            var attack = new NaiveAreaAttack();

            Assert.That(attack.Preview(NaiveShape.Ring).Count, Is.EqualTo(16));
            Assert.That(attack.Hit(NaiveShape.Ring).Count, Is.EqualTo(0));
        }
    }
}
