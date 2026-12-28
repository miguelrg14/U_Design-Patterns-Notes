namespace DesignPatterns.D29_GameLoop
{
    /// <summary>Fixed simulation steps, whatever the length of the frames.</summary>
    public sealed class FixedLoop
    {
        public const float StepSeconds = 1f / 60f;
        public const int MaxSteps = 12;

        private float accumulator, previousX, previousY;

        public Shot Shot { get; } = new Shot();

        /// <summary>Part of a step not yet simulated, from 0 to 1.</summary>
        public float Alpha => accumulator / StepSeconds;

        public float DrawnX => Shot.Done ? Shot.X : previousX + (Shot.X - previousX) * Alpha;
        public float DrawnY => Shot.Done ? Shot.Y : previousY + (Shot.Y - previousY) * Alpha;

        public void Frame(float seconds)
        {
            accumulator += seconds;
            for (int i = 0; accumulator >= StepSeconds && i < MaxSteps; i++)
            {
                previousX = Shot.X;
                previousY = Shot.Y;
                Shot.Step(StepSeconds);
                accumulator -= StepSeconds;
            }
            // Time over the limit is dropped, or a slow computer would fall further behind each frame
            accumulator %= StepSeconds;
        }
    }
}
