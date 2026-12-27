namespace DesignPatterns.D14_Decorator
{
    public sealed class Sharpen : Enchantment
    {
        public Sharpen(IAttack inner) : base(inner) { }

        protected override int Apply(int damage) => damage + 5;
    }

    public sealed class FireEdge : Enchantment
    {
        public FireEdge(IAttack inner) : base(inner) { }

        protected override int Apply(int damage) => damage + 4;
    }

    public sealed class DoubleStrike : Enchantment
    {
        public DoubleStrike(IAttack inner) : base(inner) { }

        protected override int Apply(int damage) => damage * 2;
    }
}
