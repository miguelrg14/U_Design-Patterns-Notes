namespace DesignPatterns.D12_Bridge
{
    public sealed class Bolt : Spell
    {
        public Bolt(IElement element) : base(element) { }

        public override CastResult Cast(Cell target) => Touch(Shapes.Line(target));
    }
}
