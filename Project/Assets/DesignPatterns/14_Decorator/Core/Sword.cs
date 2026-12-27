namespace DesignPatterns.D14_Decorator
{
    public sealed class Sword : IAttack
    {
        public const int Damage = 10;

        public DamageReport Strike()
        {
            var report = new DamageReport();
            report.Add(nameof(Sword), Damage);
            return report;
        }
    }
}
