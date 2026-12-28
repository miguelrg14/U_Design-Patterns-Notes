namespace DesignPatterns.D32_EventQueue
{
    /// <summary>Plays inside the call, so the caller pays for every sound at once.</summary>
    public sealed class NaiveAudio
    {
        private readonly SoundCard card;

        public NaiveAudio(SoundCard card) => this.card = card;

        public void Play(SoundRequest request) => card.Start(request);
    }
}
