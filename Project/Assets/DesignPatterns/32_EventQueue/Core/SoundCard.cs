using System.Collections.Generic;

namespace DesignPatterns.D32_EventQueue
{
    /// <summary>Does the slow work of starting a sound. The cost is simulated, not measured.</summary>
    public sealed class SoundCard
    {
        public const int LoadMilliseconds = 4;

        private readonly List<SoundRequest> started = new List<SoundRequest>();

        public IReadOnlyList<SoundRequest> Started => started;
        public int FrameCost => started.Count * LoadMilliseconds;

        public void BeginFrame() => started.Clear();

        public void Start(SoundRequest request) => started.Add(request);

        public int Voices(Sound sound)
        {
            int voices = 0;
            foreach (SoundRequest request in started)
                if (request.Sound == sound) voices++;
            return voices;
        }
    }
}
