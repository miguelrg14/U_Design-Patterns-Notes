namespace DesignPatterns.D03_LiskovSubstitution
{
    public abstract class Unit
    {
        /// <summary>Length of the patrol track in metres.</summary>
        public const float TrackEnd = 20f;

        public string Name => GetType().Name;
        public float Position { get; protected set; }
    }
}
