using NUnit.Framework;

namespace DesignPatterns.D12_Bridge
{
    public class BridgeTests
    {
        private static readonly Cell target = new Cell(3, 4);

        private static Spell[] Shaped(IElement element) =>
            new Spell[] { new Bolt(element), new Nova(element), new WallSpell(element) };

        [Test]
        public void EveryShape_WorksWithEveryElement()
        {
            IElement[] elements = { new Fire(), new Ice(), new Storm() };
            Effect[] effects = { Effect.Burn, Effect.Freeze, Effect.Shock };
            for (int e = 0; e < 3; e++)
            {
                foreach (Spell spell in Shaped(elements[e]))
                {
                    CastResult result = spell.Cast(target);
                    Assert.That(result.Cells.Count, Is.GreaterThan(0));
                    foreach (CellEffect cell in result.Cells) Assert.That(cell.Effect, Is.EqualTo(effects[e]));
                }
            }
        }

        [Test]
        public void Element_DoesNotChangeTheCells()
        {
            Spell[] fire = Shaped(new Fire());
            Spell[] ice = Shaped(new Ice());
            for (int s = 0; s < 3; s++)
            {
                var burnt = fire[s].Cast(target).Cells;
                var frozen = ice[s].Cast(target).Cells;
                Assert.That(frozen.Count, Is.EqualTo(burnt.Count));
                for (int i = 0; i < burnt.Count; i++)
                {
                    Assert.That(frozen[i].Cell.X, Is.EqualTo(burnt[i].Cell.X));
                    Assert.That(frozen[i].Cell.Z, Is.EqualTo(burnt[i].Cell.Z));
                }
            }
        }
    }
}
