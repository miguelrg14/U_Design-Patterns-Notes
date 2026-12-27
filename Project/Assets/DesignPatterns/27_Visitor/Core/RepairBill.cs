using System.Collections.Generic;

namespace DesignPatterns.D27_Visitor
{
    public sealed class RepairBill : IBaseVisitor
    {
        public const int CrateCost = 20, TurretCost = 50, ArmoredCost = 130;

        private readonly List<string> lines = new List<string>();

        public int Total { get; private set; }
        public IReadOnlyList<string> Lines => lines;

        public void Visit(Crate crate) => Add("crate", CrateCost);

        public void Visit(Turret turret) => Add("turret", TurretCost);

        public void Visit(ArmoredTurret turret) => Add("armoured turret", ArmoredCost);

        private void Add(string item, int cost)
        {
            Total += cost;
            lines.Add(item + ": " + cost);
        }
    }
}
