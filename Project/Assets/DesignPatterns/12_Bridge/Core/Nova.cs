namespace DesignPatterns.D12_Bridge
{
    public sealed class Nova : Spell
    {
        public Nova(IElement element) : base(element) { }

        public override CastResult Cast(Cell target) => Touch(Shapes.Square(target));
    }
}
