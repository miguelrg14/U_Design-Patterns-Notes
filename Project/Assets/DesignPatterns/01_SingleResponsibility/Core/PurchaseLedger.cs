using System.Collections.Generic;

namespace DesignPatterns.D01_SingleResponsibility
{
    /// <summary>What was charged. Changes only when bookkeeping changes.</summary>
    public sealed class PurchaseLedger
    {
        private readonly List<decimal> entries = new List<decimal>();

        public IReadOnlyList<decimal> Entries => entries;

        public void Record(decimal amount) => entries.Add(amount);
    }
}
