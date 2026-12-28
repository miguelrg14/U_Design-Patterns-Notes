using System;

namespace DesignPatterns.D33_DirtyFlag
{
    /// <summary>Position and angle of a node in the plane of the crane.</summary>
    public readonly struct Pose
    {
        public readonly float X, Y, Degrees;

        public Pose(float x, float y, float degrees)
        {
            X = x;
            Y = y;
            Degrees = degrees;
        }

        /// <summary>The child pose: the offset turns with the parent, then the angles add up.</summary>
        public Pose Child(float x, float y, float degrees)
        {
            float radians = Degrees * MathF.PI / 180f;
            float cos = MathF.Cos(radians), sin = MathF.Sin(radians);
            return new Pose(X + x * cos - y * sin, Y + x * sin + y * cos, Degrees + degrees);
        }
    }
}
