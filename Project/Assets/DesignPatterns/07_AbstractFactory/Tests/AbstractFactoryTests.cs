using NUnit.Framework;

namespace DesignPatterns.D07_AbstractFactory
{
    public class AbstractFactoryTests
    {
        [Test]
        public void EveryKit_MakesPiecesOfOneBiome()
        {
            foreach (IRoomKit kit in new IRoomKit[] { new LavaKit(), new IceKit() })
            {
                Biome biome = kit.CreateWall().Biome;

                Assert.That(kit.CreateDoor().Biome, Is.EqualTo(biome));
                Assert.That(kit.CreateGuardian().Biome, Is.EqualTo(biome));
            }
        }

        [Test]
        public void BiomeChangeMidRoom_DoesNotAffectCurrentRoom()
        {
            IRoomKit chosen = new LavaKit();
            var room = new RoomAssembler(chosen);
            room.PlaceNext();
            chosen = new IceKit();
            room.PlaceNext();
            room.PlaceNext();

            Assert.That(room.IsStable, Is.True);
            Assert.That(room.Pieces[2].Biome, Is.EqualTo(Biome.Lava));
            Assert.That(room.PlaceNext(), Is.Null);
            Assert.That(new RoomAssembler(chosen).PlaceNext().Biome, Is.EqualTo(Biome.Ice));
        }

        [Test]
        public void Naive_BiomeChangeMidRoom_MixesFamilies()
        {
            var room = new NaiveRoomAssembler { CurrentBiome = Biome.Lava };
            room.PlaceNext();
            room.CurrentBiome = Biome.Ice;
            room.PlaceNext();
            room.PlaceNext();

            Assert.That(room.IsStable, Is.False);
            Assert.That(RoomRules.OutOfFamily(room.Pieces), Is.EqualTo(2));
        }
    }
}
