using System.Collections.Generic;

namespace DesignPatterns.D05_DependencyInversion
{
    /// <summary>Builds its own radar, so it can never use anything else.</summary>
    public sealed class NaiveWatchtower
    {
        private readonly NaiveRadar radar = new NaiveRadar();

        public bool Fog
        {
            get => radar.Fog;
            set => radar.Fog = value;
        }

        public Report Scan(IReadOnlyList<Intruder> intruders)
        {
            var detected = new List<Intruder>();
            foreach (Intruder intruder in intruders)
                if (radar.Detects(intruder)) detected.Add(intruder);
            return new Report(detected, intruders.Count - detected.Count);
        }
    }
}
