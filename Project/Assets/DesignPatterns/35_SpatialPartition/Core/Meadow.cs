using System;
using System.Collections.Generic;

namespace DesignPatterns.D35_SpatialPartition
{
    /// <summary>A square from 0 to Size. The movers bounce at its borders.</summary>
    public sealed class Meadow
    {
        public const float Size = 10f;

        private readonly Mover[] movers;

        public Meadow(int count, int seed)
        {
            var random = new Random(seed);
            movers = new Mover[count];
            for (int i = 0; i < count; i++)
            {
                double angle = random.NextDouble() * Math.PI * 2.0;
                float speed = 0.2f + (float)random.NextDouble() * 0.5f;
                movers[i] = new Mover(i, (float)random.NextDouble() * Size, (float)random.NextDouble() * Size)
                {
                    VelocityX = (float)Math.Cos(angle) * speed,
                    VelocityZ = (float)Math.Sin(angle) * speed
                };
            }
            // The first one is watched on screen, so it starts in the middle and is slow
            movers[0].X = movers[0].Z = Size * 0.5f;
            movers[0].VelocityX *= 0.3f;
            movers[0].VelocityZ *= 0.3f;
        }

        public IReadOnlyList<Mover> Movers => movers;

        public void Step(float dt)
        {
            foreach (Mover mover in movers)
            {
                Bounce(ref mover.X, ref mover.VelocityX, dt);
                Bounce(ref mover.Z, ref mover.VelocityZ, dt);
            }
        }

        private static void Bounce(ref float position, ref float velocity, float dt)
        {
            position += velocity * dt;
            if (position >= 0f && position <= Size) return;
            position = position < 0f ? -position : 2f * Size - position;
            velocity = -velocity;
        }
    }
}
