using NUnit.Framework;

namespace DesignPatterns.D14_Decorator
{
    public class DecoratorTests
    {
        [Test]
        public void SharpenTwice_AddsTwice()
        {
            DamageReport report = new Sharpen(new Sharpen(new Sword())).Strike();

            Assert.That(report.Total, Is.EqualTo(20));
            Assert.That(report.Lines.Count, Is.EqualTo(3));
        }

        [Test]
        public void Order_ChangesTheResult()
        {
            Assert.That(new DoubleStrike(new Sharpen(new Sword())).Strike().Total, Is.EqualTo(30));
            Assert.That(new Sharpen(new DoubleStrike(new Sword())).Strike().Total, Is.EqualTo(25));
        }

        [Test]
        public void Naive_SecondSharpen_IsLost()
        {
            var sword = new NaiveSword { Sharpened = true };
            sword.Sharpened = true;

            Assert.That(sword.Strike().Total, Is.EqualTo(15));
        }
    }
}
