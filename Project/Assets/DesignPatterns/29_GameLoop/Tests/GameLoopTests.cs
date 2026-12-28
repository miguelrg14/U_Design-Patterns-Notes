using System;
using NUnit.Framework;

namespace DesignPatterns.D29_GameLoop
{
    public class GameLoopTests
    {
        private static Shot Naive(int rate)
        {
            var loop = new NaiveLoop();
            for (int i = 0; i < 1000 && !loop.Shot.Done; i++) loop.Frame(1f / rate);
            return loop.Shot;
        }

        private static Shot Fixed(int rate)
        {
            var loop = new FixedLoop();
            for (int i = 0; i < 1000 && !loop.Shot.Done; i++) loop.Frame(1f / rate);
            return loop.Shot;
        }

        [Test]
        public void Fixed_SameResultAtEveryRate()
        {
            Shot reference = Fixed(60);
            Assert.That(reference.HitWall, Is.True);

            foreach (int rate in new[] { 30, 20, 10, 7 })
            {
                Shot shot = Fixed(rate);
                Assert.That(shot.HitWall, Is.True);
                Assert.That(shot.X, Is.EqualTo(reference.X).Within(0.0001f));
                Assert.That(shot.Y, Is.EqualTo(reference.Y).Within(0.0001f));
            }
        }

        [Test]
        public void Naive_ResultDependsOnTheRate()
        {
            Assert.That(Math.Abs(Naive(60).Y - Naive(20).Y), Is.GreaterThan(0.1f));
            Assert.That(Math.Abs(Naive(60).X - Naive(7).X), Is.GreaterThan(0.5f));
        }

        [Test]
        public void Naive_TunnelsThroughTheWallWhenSlow()
        {
            Assert.That(Naive(60).HitWall, Is.True);
            Assert.That(Naive(20).HitWall, Is.True);
            Assert.That(Naive(10).HitWall, Is.True);
            Shot slow = Naive(7);
            Assert.That(slow.HitWall, Is.False);
            Assert.That(slow.X, Is.GreaterThan(Shot.WallX + Shot.WallThickness));
        }

        [Test]
        public void Fixed_LongFrameRunsOnlyTheMaximumSteps()
        {
            var loop = new FixedLoop();
            loop.Frame(10f);
            Assert.That(loop.Shot.Steps, Is.EqualTo(FixedLoop.MaxSteps));
            Assert.That(loop.Alpha, Is.InRange(0f, 1f));

            // The lost time does not come back in the next frame
            loop.Frame(FixedLoop.StepSeconds);
            Assert.That(loop.Shot.Steps, Is.InRange(FixedLoop.MaxSteps + 1, FixedLoop.MaxSteps + 2));
        }
    }
}
