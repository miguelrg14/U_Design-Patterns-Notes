using System;

namespace DesignPatterns.D11_Adapter
{
    /// <summary>Knows every device and converts its units on the spot.</summary>
    public sealed class NaiveKart
    {
        public float Offset { get; private set; }
        public float Distance { get; private set; }

        public Steering Drive(object device, float dt)
        {
            float turn, throttle;
            if (device is PadInput pad)
            {
                turn = pad.StickX;
                throttle = pad.Trigger;
            }
            else if (device is RetroWheel wheel)
            {
                // Forgets that straight ahead is 450, not 0
                turn = wheel.Angle / 900f;
                throttle = (255 - wheel.Pedal) / 255f;
            }
            else throw new ArgumentException("Unknown device", nameof(device));

            Distance += throttle * Kart.ForwardSpeed * dt;
            Offset += turn * throttle * Kart.SideSpeed * dt;
            return new Steering(turn, throttle);
        }
    }
}
