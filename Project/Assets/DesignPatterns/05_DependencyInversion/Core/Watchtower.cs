using System.Collections.Generic;

namespace DesignPatterns.D05_DependencyInversion
{
    public sealed class Watchtower
    {
        private readonly ITargetSensor sensor;

        public Watchtower(ITargetSensor sensor) => this.sensor = sensor;

        public Report Scan(IReadOnlyList<Intruder> intruders)
        {
            var detected = new List<Intruder>();
            foreach (Intruder intruder in intruders)
                if (sensor.Detects(intruder)) detected.Add(intruder);
            return new Report(detected, intruders.Count - detected.Count);
        }
    }
}
