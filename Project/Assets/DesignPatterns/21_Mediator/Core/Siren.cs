namespace DesignPatterns.D21_Mediator
{
    public sealed class Siren : RoomDevice
    {
        public Siren(IRoomDirector director) : base(director) { }

        public bool IsSounding { get; private set; }

        public void Start() => Sound(true, DeviceSignal.SirenStarted);

        public void Stop() => Sound(false, DeviceSignal.SirenStopped);

        private void Sound(bool sounding, DeviceSignal signal)
        {
            if (IsSounding == sounding) return;
            IsSounding = sounding;
            RaiseChanged();
            Report(signal);
        }
    }
}
