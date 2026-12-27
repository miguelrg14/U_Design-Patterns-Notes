namespace DesignPatterns.D12_Bridge
{
    public sealed class WallSpell : Spell
    {
        public WallSpell(IElement element) : base(element) { }

        public override CastResult Cast(Cell target) => Touch(Shapes.Row(target));
    }
}
