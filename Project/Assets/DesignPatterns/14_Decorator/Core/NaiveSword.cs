namespace DesignPatterns.D14_Decorator
{
    /// <summary>A flag per enchantment: no way to have one twice or to choose the order.</summary>
    public sealed class NaiveSword
    {
        public bool Sharpened, Burning, Doubled;

        public DamageReport Strike()
        {
            var report = new DamageReport();
            int damage = Sword.Damage;
            report.Add(nameof(NaiveSword), damage);
            if (Sharpened) report.Add(nameof(Sharpened), damage += 5);
            if (Burning) report.Add(nameof(Burning), damage += 4);
            if (Doubled) report.Add(nameof(Doubled), damage *= 2);
            return report;
        }
    }
}
