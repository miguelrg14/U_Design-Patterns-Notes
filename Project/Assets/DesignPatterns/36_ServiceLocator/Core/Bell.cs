namespace DesignPatterns.D36_ServiceLocator
{
    public sealed class Bell
    {
        public void Ring() => Services.Sound.Play("bell");
    }
}
