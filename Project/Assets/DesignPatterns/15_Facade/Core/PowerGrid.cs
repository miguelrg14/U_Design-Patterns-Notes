namespace DesignPatterns.D15_Facade
{
    public sealed class PowerGrid
    {
        public bool Online { get; private set; }

        public bool Start()
        {
            if (Online) return false;
            Online = true;
            return true;
        }
    }
}
