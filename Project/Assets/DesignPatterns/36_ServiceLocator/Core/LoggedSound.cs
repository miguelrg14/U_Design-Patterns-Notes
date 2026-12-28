using System.Collections.Generic;

namespace DesignPatterns.D36_ServiceLocator
{
    /// <summary>Writes down each request and passes it on.</summary>
    public sealed class LoggedSound : ISoundService
    {
        private readonly ISoundService inner;
        private readonly ICollection<string> log;

        public LoggedSound(ISoundService inner, ICollection<string> log)
        {
            this.inner = inner;
            this.log = log;
        }

        public void Play(string clip)
        {
            log.Add(clip);
            inner.Play(clip);
        }
    }
}
