using System.Collections.Generic;

namespace DesignPatterns.D14_Decorator
{
    public readonly struct DamageLine
    {
        public readonly string Source;
        public readonly int Total;

        public DamageLine(string source, int total)
        {
            Source = source;
            Total = total;
        }
    }

    /// <summary>The damage of one strike and how it was reached.</summary>
    public sealed class DamageReport
    {
        private readonly List<DamageLine> lines = new List<DamageLine>();

        public IReadOnlyList<DamageLine> Lines => lines;
        public int Total => lines.Count == 0 ? 0 : lines[lines.Count - 1].Total;

        public void Add(string source, int total) => lines.Add(new DamageLine(source, total));
    }
}
