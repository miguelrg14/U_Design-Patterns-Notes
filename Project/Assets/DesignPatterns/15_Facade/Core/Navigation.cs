namespace DesignPatterns.D15_Facade
{
    public sealed class Navigation
    {
        private readonly PowerGrid power;

        public Navigation(PowerGrid power) => this.power = power;

        public string Course { get; private set; }

        public bool Plot(string destination)
        {
            if (!power.Online || string.IsNullOrEmpty(destination)) return false;
            Course = destination;
            return true;
        }
    }
}
