using NUnit.Framework;

namespace DesignPatterns.D27_Visitor
{
    public class VisitorTests
    {
        private static IBaseItem[] Base() => new IBaseItem[] { new Crate(), new Turret(), new ArmoredTurret() };

        private sealed class Census : IBaseVisitor
        {
            public string Seen = "";

            public void Visit(Crate crate) => Seen += "c";
            public void Visit(Turret turret) => Seen += "t";
            public void Visit(ArmoredTurret turret) => Seen += "a";
        }

        [Test]
        public void ArmoredTurret_IsBilledAsArmored()
        {
            var bill = new RepairBill();
            foreach (IBaseItem item in Base()) item.Accept(bill);

            Assert.That(bill.Total, Is.EqualTo(200));
            Assert.That(bill.Lines.Count, Is.EqualTo(3));
        }

        [Test]
        public void NewReport_NeedsNoChangeInItems()
        {
            var census = new Census();
            foreach (IBaseItem item in Base()) item.Accept(census);

            Assert.That(census.Seen, Is.EqualTo("cta"));
        }

        [Test]
        public void Naive_ArmoredTurret_IsBilledAsPlain()
        {
            var bill = new NaiveRepairBill();
            foreach (IBaseItem item in Base()) bill.Add(item);

            Assert.That(bill.Total, Is.EqualTo(120));
        }
    }
}
