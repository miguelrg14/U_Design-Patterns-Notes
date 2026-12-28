namespace DesignPatterns.D32_EventQueue
{
    public readonly struct SoundRequest
    {
        public readonly Sound Sound;
        public readonly float Volume;

        public SoundRequest(Sound sound, float volume)
        {
            Sound = sound;
            Volume = volume;
        }
    }
}
