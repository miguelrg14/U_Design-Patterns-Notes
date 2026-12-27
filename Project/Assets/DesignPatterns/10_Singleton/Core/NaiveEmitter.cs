namespace DesignPatterns.D10_Singleton
{
    public sealed class NaiveEmitter
    {
        private readonly NaiveVoicePool pool = new NaiveVoicePool();

        public NaiveEmitter(string clip) => Clip = clip;

        public string Clip { get; }
        public int InUse => pool.InUse;

        public bool Play() => pool.TryPlay(Clip);

        public void Stop() => pool.Stop();
    }
}
