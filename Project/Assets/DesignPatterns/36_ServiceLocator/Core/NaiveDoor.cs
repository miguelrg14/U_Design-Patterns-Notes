namespace DesignPatterns.D36_ServiceLocator
{
    public sealed class NaiveDoor
    {
        public SpeakerSound Speaker { get; } = new SpeakerSound();

        public void Open() => Speaker.Play("door");
    }
}
