using System.Collections.Generic;

namespace DesignPatterns.D36_ServiceLocator
{
    public sealed class SpeakerSound : ISoundService
    {
        private readonly List<string> played = new List<string>();

        public bool Muted { get; set; }
        public IReadOnlyList<string> Played => played;

        public void Play(string clip)
        {
            if (!Muted) played.Add(clip);
        }
    }
}
