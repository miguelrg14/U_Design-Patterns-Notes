using System.Collections.Generic;

namespace DesignPatterns.D27_Visitor
{
    /// <summary>Damage one blast would do to each item.</summary>
    public sealed class BlastReport : IBaseVisitor
    {
        public const int CrateDamage = 100, TurretDamage = 60, ArmoredDamage = 15;

        private readonly List<string> lines = new List<string>();

        public int Total { get; private set; }
        public IReadOnlyList<string> Lines => lines;

        public void Visit(Crate crate) => Add("crate", CrateDamage);

        public void Visit(Turret turret) => Add("turret", TurretDamage);

        public void Visit(ArmoredTurret turret) => Add("armoured turret", ArmoredDamage);

        private void Add(string item, int damage)
        {
            Total += damage;
            lines.Add(item + ": " + damage + " damage");
        }
    }
}
