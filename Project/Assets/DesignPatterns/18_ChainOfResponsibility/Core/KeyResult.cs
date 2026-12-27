using System.Collections.Generic;

namespace DesignPatterns.D18_ChainOfResponsibility
{
    /// <summary>Which layers saw a key and which one took it.</summary>
    public sealed class KeyResult
    {
        internal readonly List<InputLayer> Seen = new List<InputLayer>();

        public IReadOnlyList<InputLayer> Visited => Seen;

        /// <summary>Null when nobody took the key.</summary>
        public InputLayer HandledBy { get; internal set; }
    }
}
