namespace DesignPatterns.D27_Visitor
{
    /// <summary>Asks each item what it is, in an order that hides one of the answers.</summary>
    public sealed class NaiveRepairBill
    {
        public int Total { get; private set; }

        public int Add(IBaseItem item)
        {
            int cost = 0;
            if (item is Crate) cost = RepairBill.CrateCost;
            else if (item is Turret) cost = RepairBill.TurretCost;
            else if (item is ArmoredTurret) cost = RepairBill.ArmoredCost; // never reached
            Total += cost;
            return cost;
        }
    }
}
