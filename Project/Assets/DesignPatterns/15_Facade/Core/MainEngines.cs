namespace DesignPatterns.D15_Facade
{
    public sealed class MainEngines
    {
        private readonly PowerGrid power;
        private readonly Navigation navigation;
        private readonly Airlock airlock;

        public MainEngines(PowerGrid power, Navigation navigation, Airlock airlock)
        {
            this.power = power;
            this.navigation = navigation;
            this.airlock = airlock;
        }

        public bool Firing { get; private set; }

        public bool Ignite()
        {
            if (Firing || !power.Online || navigation.Course == null) return false;
            Firing = true;
            airlock.Thrust();
            return true;
        }
    }
}
