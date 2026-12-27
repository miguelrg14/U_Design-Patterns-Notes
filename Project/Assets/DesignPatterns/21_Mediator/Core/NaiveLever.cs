using System;

namespace DesignPatterns.D21_Mediator
{
    /// <summary>Drives the gate and the lamp itself. It was written before there was a siren.</summary>
    public sealed class NaiveLever
    {
        private readonly NaiveGate gate;
        private readonly NaiveLamp lamp;

        public NaiveLever(NaiveGate gate, NaiveLamp lamp)
        {
            this.gate = gate;
            this.lamp = lamp;
        }

        public bool IsDown { get; private set; }

        public event Action Changed;

        public void Pull()
        {
            IsDown = !IsDown;
            Changed?.Invoke();
            gate.Set(!gate.IsOpen);
            lamp.Set(gate.IsOpen);
        }
    }
}
