using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DesignPatterns.D01_SingleResponsibility
{
    /// <summary>One class that keeps the lines, writes the receipt and takes the money.</summary>
    public sealed class NaiveShopCounter
    {
        private readonly List<CartLine> lines = new List<CartLine>();
        private readonly List<decimal> entries = new List<decimal>();

        public bool WholeGold { get; set; }
        public IReadOnlyList<CartLine> Lines => lines;
        public IReadOnlyList<decimal> Entries => entries;

        public void Add(string name, decimal price) => lines.Add(new CartLine(name, price));

        public string Receipt()
        {
            var text = new StringBuilder();
            decimal total = 0m;
            foreach (CartLine line in lines)
            {
                total += PriceOf(line);
                text.Append(line.Name).Append("  ")
                    .Append(PriceOf(line).ToString("0.#", CultureInfo.InvariantCulture)).Append('\n');
            }
            return text.Append("TOTAL  ").Append(total.ToString("0.#", CultureInfo.InvariantCulture)).ToString();
        }

        public decimal Pay()
        {
            decimal total = 0m;
            foreach (CartLine line in lines) total += PriceOf(line);
            entries.Add(total);
            return total;
        }

        // Added for the receipt request; the charge was already calling it
        private decimal PriceOf(CartLine line) =>
            WholeGold ? Math.Round(line.Price, MidpointRounding.AwayFromZero) : line.Price;
    }
}
