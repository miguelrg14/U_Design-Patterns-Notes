namespace DesignPatterns.D21_Mediator
{
    public sealed class Gate : RoomDevice
    {
        public Gate(IRoomDirector director) : base(director) { }

        public bool IsOpen { get; private set; }

        public void Set(bool open)
        {
            if (IsOpen == open) return;
            IsOpen = open;
            RaiseChanged();
        }
    }
}
