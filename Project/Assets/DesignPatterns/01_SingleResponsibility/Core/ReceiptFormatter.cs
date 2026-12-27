using System;
using System.Globalization;
using System.Text;

namespace DesignPatterns.D01_SingleResponsibility
{
    /// <summary>How a purchase reads. Changes only when the receipt changes.</summary>
    public sealed class ReceiptFormatter
    {
        public bool WholeGold { get; set; }

        public string Format(Cart cart)
        {
            var text = new StringBuilder();
            foreach (CartLine line in cart.Lines)
                text.Append(line.Name).Append("  ").Append(Gold(line.Price)).Append('\n');
            return text.Append("TOTAL  ").Append(Gold(cart.Total)).ToString();
        }

        private string Gold(decimal amount)
        {
            if (WholeGold) amount = Math.Round(amount, MidpointRounding.AwayFromZero);
            return amount.ToString("0.#", CultureInfo.InvariantCulture);
        }
    }
}
