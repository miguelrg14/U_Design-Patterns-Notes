using NUnit.Framework;

namespace DesignPatterns.D01_SingleResponsibility
{
    public class SingleResponsibilityTests
    {
        private static Cart FilledCart()
        {
            var cart = new Cart();
            cart.Add("Potion", 1.6m);
            cart.Add("Arrows", 2.4m);
            cart.Add("Rope", 3.6m);
            return cart;
        }

        [Test]
        public void Total_IsNotAffectedByReceiptFormat()
        {
            Cart cart = FilledCart();
            new ReceiptFormatter { WholeGold = true }.Format(cart);

            Assert.That(cart.Total, Is.EqualTo(7.6m));
        }

        [Test]
        public void Receipt_RoundsOnlyTheText()
        {
            Cart cart = FilledCart();
            string receipt = new ReceiptFormatter { WholeGold = true }.Format(cart);

            Assert.That(receipt, Is.EqualTo("Potion  2\nArrows  2\nRope  4\nTOTAL  8"));
            Assert.That(cart.Lines[0].Price, Is.EqualTo(1.6m));
        }

        [Test]
        public void Naive_WholeGold_ChangesTheCharge()
        {
            var counter = new NaiveShopCounter();
            counter.Add("Potion", 1.6m);
            counter.Add("Arrows", 2.4m);
            counter.Add("Rope", 3.6m);
            counter.WholeGold = true;

            Assert.That(counter.Pay(), Is.EqualTo(8m));
        }
    }
}
