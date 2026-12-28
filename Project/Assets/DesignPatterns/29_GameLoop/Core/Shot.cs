namespace DesignPatterns.D29_GameLoop
{
    /// <summary>One cannon ball in metres and seconds.</summary>
    public sealed class Shot
    {
        public const float Gravity = 10f;
        public const float WallX = 10.75f, WallThickness = 0.2f, WallHeight = 2f;

        public float X { get; private set; }
        public float Y { get; private set; }
        public float VelocityX { get; private set; } = 9f;
        public float VelocityY { get; private set; } = 7.1f;
        public int Steps { get; private set; }
        public bool HitWall { get; private set; }
        public bool Done { get; private set; }

        public void Step(float seconds)
        {
            if (Done) return;
            Steps++;
            // Semi-implicit Euler: the velocity changes first
            VelocityY -= Gravity * seconds;
            X += VelocityX * seconds;
            Y += VelocityY * seconds;
            if (Y <= 0f)
            {
                Y = 0f;
                Done = true;
            }
            // Only the end of the step is tested, so a long step can jump over the wall
            if (X >= WallX && X <= WallX + WallThickness && Y < WallHeight) HitWall = Done = true;
        }
    }
}
