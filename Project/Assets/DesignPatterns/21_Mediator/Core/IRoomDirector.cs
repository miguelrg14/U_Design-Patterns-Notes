namespace DesignPatterns.D21_Mediator
{
    public enum DeviceSignal { Pulled, SirenStarted, SirenStopped }

    /// <summary>Mediator: the only thing a device can talk to.</summary>
    public interface IRoomDirector
    {
        void Notify(RoomDevice sender, DeviceSignal signal);
    }
}
