namespace DesignPatterns.D15_Facade
{
    /// <summary>The captain's sequence written a second time, without the airlock.</summary>
    public sealed class NaiveAutopilot
    {
        private readonly PowerGrid power;
        private readonly Navigation navigation;
        private readonly MainEngines engines;

        public NaiveAutopilot(PowerGrid power, Navigation navigation, MainEngines engines)
        {
            this.power = power;
            this.navigation = navigation;
            this.engines = engines;
        }

        public LaunchResult Engage(string destination)
        {
            var result = new LaunchResult();
            result.Add(nameof(PowerGrid), "power on", power.Start());
            result.Add(nameof(Navigation), "course plotted", navigation.Plot(destination));
            result.Add(nameof(MainEngines), "engines lit", engines.Ignite());
            return result;
        }
    }
}
