namespace DesignPatterns.D36_ServiceLocator
{
    public sealed class NaiveChest
    {
        public SpeakerSound Speaker { get; } = new SpeakerSound();

        public void Open() => Speaker.Play("chest");
    }
}
