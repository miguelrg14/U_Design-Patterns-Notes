namespace DesignPatterns.D21_Mediator
{
    public sealed class Lever : RoomDevice
    {
        public Lever(IRoomDirector director) : base(director) { }

        public bool IsDown { get; private set; }

        public void Pull()
        {
            IsDown = !IsDown;
            RaiseChanged();
            Report(DeviceSignal.Pulled);
        }
    }
}
