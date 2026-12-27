using NUnit.Framework;

namespace DesignPatterns.D16_Flyweight
{
    public class FlyweightTests
    {
        private static readonly string[] names = { "oak", "pine", "birch" };

        [Test]
        public void Catalog_ReturnsTheSameInstance()
        {
            var catalog = new SpeciesCatalog();

            Assert.That(catalog.Get("oak"), Is.SameAs(catalog.Get("oak")));
            Assert.That(catalog.Get("pine"), Is.Not.SameAs(catalog.Get("oak")));
        }

        [Test]
        public void OutlineBytes_DependOnSpeciesNotTrees()
        {
            var catalog = new SpeciesCatalog();
            var forest = new Forest();
            for (int i = 0; i < 2000; i++) forest.Plant(catalog.Get(names[i % 3]), i, 0f, 1f);

            Assert.That(forest.OutlineBytes(), Is.EqualTo(3 * 1024));
        }

        [Test]
        public void Naive_OutlineBytes_GrowWithTrees()
        {
            var forest = new NaiveForest();
            for (int i = 0; i < 2000; i++) forest.Plant(names[i % 3], i, 0f, 1f);

            Assert.That(forest.OutlineBytes(), Is.EqualTo(2000 * 1024));
        }
    }
}
