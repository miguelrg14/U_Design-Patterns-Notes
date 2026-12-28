namespace DesignPatterns.D29_GameLoop
{
    /// <summary>One simulation step for each frame, as long as the frame.</summary>
    public sealed class NaiveLoop
    {
        public Shot Shot { get; } = new Shot();

        public void Frame(float seconds)
        {
            Shot.Step(seconds);
        }
    }
}
