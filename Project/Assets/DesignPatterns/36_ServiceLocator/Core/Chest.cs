namespace DesignPatterns.D36_ServiceLocator
{
    public sealed class Chest
    {
        public void Open() => Services.Sound.Play("chest");
    }
}
