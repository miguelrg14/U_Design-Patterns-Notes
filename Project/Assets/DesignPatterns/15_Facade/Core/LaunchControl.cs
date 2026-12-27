namespace DesignPatterns.D15_Facade
{
    /// <summary>Facade: the one place that knows the launch order.</summary>
    public sealed class LaunchControl
    {
        private readonly PowerGrid power;
        private readonly Airlock airlock;
        private readonly Navigation navigation;
        private readonly MainEngines engines;

        public LaunchControl(PowerGrid power, Airlock airlock, Navigation navigation, MainEngines engines)
        {
            this.power = power;
            this.airlock = airlock;
            this.navigation = navigation;
            this.engines = engines;
        }

        public LaunchResult Launch(string destination)
        {
            var result = new LaunchResult();
            result.Add(nameof(PowerGrid), "power on", power.Start());
            result.Add(nameof(Airlock), "airlock closed", airlock.Close());
            result.Add(nameof(Navigation), "course plotted", navigation.Plot(destination));
            result.Add(nameof(MainEngines), "engines lit", engines.Ignite());
            return result;
        }
    }
}
