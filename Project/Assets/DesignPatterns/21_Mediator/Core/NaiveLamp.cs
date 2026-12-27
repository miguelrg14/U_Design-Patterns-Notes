using System;

namespace DesignPatterns.D21_Mediator
{
    public sealed class NaiveLamp
    {
        public bool IsLit { get; private set; }

        public event Action Changed;

        public void Set(bool lit)
        {
            if (IsLit == lit) return;
            IsLit = lit;
            Changed?.Invoke();
        }
    }
}
