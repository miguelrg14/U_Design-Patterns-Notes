namespace DesignPatterns.D21_Mediator
{
    /// <summary>Concrete mediator: holds the devices and every rule of the room.</summary>
    public sealed class VaultDirector : IRoomDirector
    {
        public VaultDirector()
        {
            Lever = new Lever(this);
            Gate = new Gate(this);
            Lamp = new Lamp(this);
            Siren = new Siren(this);
        }

        public Lever Lever { get; }
        public Gate Gate { get; }
        public Lamp Lamp { get; }
        public Siren Siren { get; }

        public void Notify(RoomDevice sender, DeviceSignal signal)
        {
            switch (signal)
            {
                case DeviceSignal.Pulled:
                    if (!Siren.IsSounding) SetGate(!Gate.IsOpen);
                    break;
                case DeviceSignal.SirenStarted:
                    SetGate(false);
                    break;
            }
        }

        private void SetGate(bool open)
        {
            Gate.Set(open);
            Lamp.Set(open);
        }
    }
}
