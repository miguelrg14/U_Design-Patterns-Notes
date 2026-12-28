namespace DesignPatterns.D36_ServiceLocator
{
    public sealed class NaiveBell
    {
        public SpeakerSound Speaker { get; } = new SpeakerSound();

        public void Ring() => Speaker.Play("bell");
    }
}
