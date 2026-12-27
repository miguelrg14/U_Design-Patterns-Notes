namespace DesignPatterns.D21_Mediator
{
    public sealed class Lamp : RoomDevice
    {
        public Lamp(IRoomDirector director) : base(director) { }

        public bool IsLit { get; private set; }

        public void Set(bool lit)
        {
            if (IsLit == lit) return;
            IsLit = lit;
            RaiseChanged();
        }
    }
}
