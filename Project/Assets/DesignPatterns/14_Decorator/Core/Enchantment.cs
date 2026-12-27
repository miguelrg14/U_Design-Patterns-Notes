namespace DesignPatterns.D14_Decorator
{
    /// <summary>Decorator: is an attack and wraps one, so layers stack in any order and number.</summary>
    public abstract class Enchantment : IAttack
    {
        protected Enchantment(IAttack inner) => Inner = inner;

        public IAttack Inner { get; }

        public DamageReport Strike()
        {
            DamageReport report = Inner.Strike();
            report.Add(GetType().Name, Apply(report.Total));
            return report;
        }

        protected abstract int Apply(int damage);
    }
}
