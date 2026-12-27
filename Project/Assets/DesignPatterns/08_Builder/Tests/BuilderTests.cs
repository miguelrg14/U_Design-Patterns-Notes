using System;
using NUnit.Framework;

namespace DesignPatterns.D08_Builder
{
    public class BuilderTests
    {
        [Test]
        public void Scout_HasThreeEnginesAndOneGun()
        {
            var builder = new ShipBuilder();
            new Shipyard().ConstructScout(builder);
            Ship scout = builder.Build();

            Assert.That(scout.Engines, Is.EqualTo(3));
            Assert.That(scout.Guns, Is.EqualTo(1));
            Assert.That(scout.Speed, Is.EqualTo(90));
            Assert.That(scout.Parts, Is.EqualTo(new[]
                { ShipPart.Hull, ShipPart.Engine, ShipPart.Engine, ShipPart.Engine, ShipPart.Gun }));
        }

        [Test]
        public void Build_WithoutEngine_Throws()
        {
            var builder = new ShipBuilder();
            builder.AddHull(1);
            builder.AddGuns(1);

            Assert.That(() => builder.Build(), Throws.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void SameSteps_ProduceMatchingShipAndPartsList()
        {
            var yard = new Shipyard();
            var ships = new ShipBuilder();
            var lists = new PartsListBuilder();
            yard.ConstructHauler(ships);
            yard.ConstructHauler(lists);
            Ship ship = ships.Build();

            Assert.That(lists.Build().Lines, Is.EqualTo(new[]
                { "hull, size " + ship.Hull, ship.Engines + " x engine", ship.Cargo + " x cargo pod" }));
        }

        [Test]
        public void Naive_SwappedArguments_GiveASlowScout()
        {
            var scout = new NaiveShip(1, 1, 3, 0);

            Assert.That(scout.Speed, Is.EqualTo(15));
        }
    }
}
