using System;

namespace DesignPatterns.D21_Mediator
{
    /// <summary>Colleague: knows the director and none of the other devices.</summary>
    public abstract class RoomDevice
    {
        private readonly IRoomDirector director;

        protected RoomDevice(IRoomDirector director) => this.director = director;

        public event Action Changed;

        protected void RaiseChanged() => Changed?.Invoke();

        protected void Report(DeviceSignal signal) => director.Notify(this, signal);
    }
}
