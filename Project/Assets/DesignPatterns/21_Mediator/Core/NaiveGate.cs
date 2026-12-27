using System;

namespace DesignPatterns.D21_Mediator
{
    public sealed class NaiveGate
    {
        public bool IsOpen { get; private set; }

        public event Action Changed;

        public void Set(bool open)
        {
            if (IsOpen == open) return;
            IsOpen = open;
            Changed?.Invoke();
        }
    }
}
