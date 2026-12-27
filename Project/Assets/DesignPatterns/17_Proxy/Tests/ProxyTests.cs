using NUnit.Framework;

namespace DesignPatterns.D17_Proxy
{
    public class ProxyTests
    {
        [Test]
        public void CreatingTheMap_LoadsNothing()
        {
            var meter = new LoadMeter();
            new WorldMap(meter);

            Assert.That(meter.Units, Is.EqualTo(0));
        }

        [Test]
        public void OpeningTwice_LoadsOnce()
        {
            var meter = new LoadMeter();
            var map = new WorldMap(meter);

            RegionData first = map.Open(3);

            Assert.That(map.Open(3), Is.SameAs(first));
            Assert.That(meter.Units, Is.EqualTo(MapRegion.LoadCost));
        }

        [Test]
        public void Naive_LoadsEverythingUpFront()
        {
            var meter = new LoadMeter();
            new NaiveWorldMap(meter);

            Assert.That(meter.Units, Is.EqualTo(480));
        }
    }
}
