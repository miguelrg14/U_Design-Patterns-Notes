using System.Collections.Generic;

namespace DesignPatterns.D08_Builder
{
    public sealed class PartsList
    {
        internal PartsList(IReadOnlyList<string> lines) => Lines = lines;

        public IReadOnlyList<string> Lines { get; }
    }
}
