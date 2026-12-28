namespace DesignPatterns.D36_ServiceLocator
{
    public sealed class Door
    {
        public void Open() => Services.Sound.Play("door");
    }
}
