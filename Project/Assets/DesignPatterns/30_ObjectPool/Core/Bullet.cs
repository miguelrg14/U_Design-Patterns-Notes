using System;

namespace DesignPatterns.D30_ObjectPool
{
    /// <summary>A bullet with a trail of its last positions.</summary>
    public sealed class Bullet
    {
        public const int TrailPoints = 32;
        public const float Gravity = 8f;
        public const float LifeSeconds = 1.5f;

        /// <summary>Estimated: the trail and eight more 4 byte fields, without the object headers.</summary>
        public const int SizeBytes = (TrailPoints * 3 + 8) * sizeof(float);

        /// <summary>x, y, z of each point, newest first.</summary>
        public readonly float[] Trail = new float[TrailPoints * 3];

        public float X { get; private set; }
        public float Y { get; private set; }
        public float Z { get; private set; }
        public float VelocityX { get; private set; }
        public float VelocityY { get; private set; }
        public float VelocityZ { get; private set; }
        public float Life { get; private set; }
        public int TrailCount { get; private set; }

        /// <summary>Sets every field, because a pooled bullet still holds its last flight.</summary>
        public void Launch(float x, float y, float z, float velocityX, float velocityY, float velocityZ)
        {
            X = x;
            Y = y;
            Z = z;
            VelocityX = velocityX;
            VelocityY = velocityY;
            VelocityZ = velocityZ;
            Life = LifeSeconds;
            TrailCount = 0;
            Array.Clear(Trail, 0, Trail.Length);
        }

        /// <summary>False when its life is over.</summary>
        public bool Advance(float seconds)
        {
            Array.Copy(Trail, 0, Trail, 3, Trail.Length - 3);
            Trail[0] = X;
            Trail[1] = Y;
            Trail[2] = Z;
            if (TrailCount < TrailPoints) TrailCount++;

            VelocityY -= Gravity * seconds;
            X += VelocityX * seconds;
            Y += VelocityY * seconds;
            Z += VelocityZ * seconds;
            Life -= seconds;
            return Life > 0f;
        }
    }
}
