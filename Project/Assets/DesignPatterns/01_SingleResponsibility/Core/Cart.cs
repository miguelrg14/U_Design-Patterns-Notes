using System.Collections.Generic;

namespace DesignPatterns.D01_SingleResponsibility
{
    /// <summary>What is being bought. Changes only when the rules of a purchase change.</summary>
    public sealed class Cart
    {
        private readonly List<CartLine> lines = new List<CartLine>();

        public IReadOnlyList<CartLine> Lines => lines;

        public decimal Total
        {
            get
            {
                decimal total = 0m;
                foreach (CartLine line in lines) total += line.Price;
                return total;
            }
        }

        public void Add(string name, decimal price) => lines.Add(new CartLine(name, price));
    }
}
