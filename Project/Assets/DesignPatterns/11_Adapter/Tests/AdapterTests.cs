using NUnit.Framework;

namespace DesignPatterns.D11_Adapter
{
    public class AdapterTests
    {
        [Test]
        public void CentredWheel_ReadsAsZeroTurn()
        {
            var wheel = new RetroWheel();
            var adapter = new WheelAdapter(wheel);

            Assert.That(adapter.Read().Turn, Is.EqualTo(0f));
            wheel.Angle = 0;
            Assert.That(adapter.Read().Turn, Is.EqualTo(-1f));
            wheel.Angle = 900;
            Assert.That(adapter.Read().Turn, Is.EqualTo(1f));
        }

        [Test]
        public void ReleasedPedal_ReadsAsZeroThrottle()
        {
            var wheel = new RetroWheel();
            var adapter = new WheelAdapter(wheel);

            Assert.That(adapter.Read().Throttle, Is.EqualTo(0f));
            wheel.Pedal = 0;
            Assert.That(adapter.Read().Throttle, Is.EqualTo(1f));
        }

        [Test]
        public void Naive_CentredWheel_Turns()
        {
            var kart = new NaiveKart();
            Steering steering = kart.Drive(new RetroWheel { Pedal = 0 }, 1f);

            Assert.That(steering.Turn, Is.EqualTo(0.5f));
            Assert.That(kart.Offset, Is.EqualTo(1.5f).Within(0.001f));
        }
    }
}
