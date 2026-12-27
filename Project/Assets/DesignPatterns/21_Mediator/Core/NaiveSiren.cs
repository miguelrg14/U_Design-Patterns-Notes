using System;

namespace DesignPatterns.D21_Mediator
{
    /// <summary>Added later: shuts the gate once, and nobody else learns about the alarm.</summary>
    public sealed class NaiveSiren
    {
        private readonly NaiveGate gate;

        public NaiveSiren(NaiveGate gate) => this.gate = gate;

        public bool IsSounding { get; private set; }

        public event Action Changed;

        public void Start() => Sound(true);

        public void Stop() => Sound(false);

        private void Sound(bool sounding)
        {
            if (IsSounding == sounding) return;
            IsSounding = sounding;
            Changed?.Invoke();
            if (sounding) gate.Set(false);
        }
    }
}
