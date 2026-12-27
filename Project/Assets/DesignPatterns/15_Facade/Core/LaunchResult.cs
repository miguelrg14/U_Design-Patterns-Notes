using System.Collections.Generic;

namespace DesignPatterns.D15_Facade
{
    public readonly struct LaunchStep
    {
        public readonly string Subsystem, Action;
        public readonly bool Ok;

        public LaunchStep(string subsystem, string action, bool ok)
        {
            Subsystem = subsystem;
            Action = action;
            Ok = ok;
        }
    }

    public sealed class LaunchResult
    {
        private readonly List<LaunchStep> steps = new List<LaunchStep>();

        public IReadOnlyList<LaunchStep> Steps => steps;

        public void Add(string subsystem, string action, bool ok) => steps.Add(new LaunchStep(subsystem, action, ok));
    }
}
