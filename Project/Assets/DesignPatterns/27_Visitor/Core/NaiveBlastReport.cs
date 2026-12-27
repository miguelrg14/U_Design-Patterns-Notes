namespace DesignPatterns.D27_Visitor
{
    /// <summary>The second report starts as a copy of the first chain.</summary>
    public sealed class NaiveBlastReport
    {
        public int Total { get; private set; }

        public int Add(IBaseItem item)
        {
            int damage = 0;
            if (item is Crate) damage = BlastReport.CrateDamage;
            else if (item is Turret) damage = BlastReport.TurretDamage;
            else if (item is ArmoredTurret) damage = BlastReport.ArmoredDamage; // never reached
            Total += damage;
            return damage;
        }
    }
}
