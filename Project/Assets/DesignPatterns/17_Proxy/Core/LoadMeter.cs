using System;

namespace DesignPatterns.D17_Proxy
{
    /// <summary>Counts what has been spent on loading.</summary>
    public sealed class LoadMeter
    {
        public int Units { get; private set; }

        public event Action<string> Loaded;

        public void Add(string region, int units)
        {
            Units += units;
            Loaded?.Invoke(region);
        }
    }
}
