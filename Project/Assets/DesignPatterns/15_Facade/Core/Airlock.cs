using System;

namespace DesignPatterns.D15_Facade
{
    /// <summary>Open while docked. An open airlock under thrust empties the ship.</summary>
    public sealed class Airlock
    {
        private const int Loss = 60;

        private bool underThrust;

        public bool Closed { get; private set; }
        public int Oxygen { get; private set; } = 100;

        public bool Close()
        {
            if (Closed) return false;
            Closed = true;
            return true;
        }

        public bool Open()
        {
            if (!Closed) return false;
            Closed = false;
            if (underThrust) Vent();
            return true;
        }

        internal void Thrust()
        {
            underThrust = true;
            if (!Closed) Vent();
        }

        private void Vent() => Oxygen = Math.Max(0, Oxygen - Loss);
    }
}
