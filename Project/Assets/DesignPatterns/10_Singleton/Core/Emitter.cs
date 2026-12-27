namespace DesignPatterns.D10_Singleton
{
    public sealed class Emitter
    {
        public Emitter(string clip) => Clip = clip;

        public string Clip { get; }

        public bool Play() => VoicePool.Instance.TryPlay(Clip);
    }
}
