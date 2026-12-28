namespace DesignPatterns.D36_ServiceLocator
{
    /// <summary>Null object: callers never have to ask whether there is a service.</summary>
    public sealed class SilentSound : ISoundService
    {
        public void Play(string clip) { }
    }
}
