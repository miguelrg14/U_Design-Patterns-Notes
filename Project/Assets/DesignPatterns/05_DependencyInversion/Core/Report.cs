using System.Collections.Generic;

namespace DesignPatterns.D05_DependencyInversion
{
    public sealed class Report
    {
        public readonly IReadOnlyList<Intruder> Detected;
        public readonly int Missed;

        public Report(IReadOnlyList<Intruder> detected, int missed)
        {
            Detected = detected;
            Missed = missed;
        }
    }
}
