using System.Collections.Generic;

// The single static instance is the subject of this demo
#pragma warning disable UAL0010, UAL0013

namespace DesignPatterns.D10_Singleton
{
    /// <summary>One pool for the one audio device. Created on first use; not thread safe.</summary>
    public sealed class VoicePool
    {
        public const int Capacity = 8;

        private static VoicePool instance;
        private readonly List<string> playing = new List<string>();

        private VoicePool() { }

        public static VoicePool Instance => instance ?? (instance = new VoicePool());

        public IReadOnlyList<string> Playing => playing;
        public int InUse => playing.Count;

        public bool TryPlay(string clip)
        {
            if (playing.Count >= Capacity) return false;
            playing.Add(clip);
            return true;
        }

        public void Stop() => playing.Clear();

        /// <summary>For tests and the start of Play mode: statics survive without a domain reload.</summary>
        internal static void Drop() => instance = null;
    }
}
