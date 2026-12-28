// The global access point is the subject of this demo
#pragma warning disable UAL0010, UAL0013

namespace DesignPatterns.D36_ServiceLocator
{
    public static class Services
    {
        private static ISoundService sound = new SilentSound();

        public static ISoundService Sound => sound;

        public static void Provide(ISoundService service) => sound = service ?? new SilentSound();

        /// <summary>For tests and the start of Play mode: statics survive without a domain reload.</summary>
        public static void Reset() => Provide(null);
    }
}
