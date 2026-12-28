namespace DesignPatterns.D32_EventQueue
{
    /// <summary>Stores requests in a ring of fixed size and plays them later, within a budget.</summary>
    public sealed class AudioQueue
    {
        private readonly SoundCard card;
        private readonly SoundRequest[] ring;
        private int head;

        public AudioQueue(SoundCard card, int capacity)
        {
            this.card = card;
            ring = new SoundRequest[capacity];
        }

        public int Count { get; private set; }
        public int Capacity => ring.Length;
        public int Refused { get; private set; }

        /// <summary>0 is the next one to play.</summary>
        public SoundRequest Waiting(int index) => ring[(head + index) % ring.Length];

        public bool Post(SoundRequest request)
        {
            if (Count == ring.Length)
            {
                Refused++;
                return false;
            }
            ring[(head + Count) % ring.Length] = request;
            Count++;
            return true;
        }

        public void Pump(int budgetMilliseconds)
        {
            for (int left = budgetMilliseconds; Count > 0 && left >= SoundCard.LoadMilliseconds; left -= SoundCard.LoadMilliseconds)
                card.Start(TakeJoined());
        }

        // Takes the oldest request together with all others for the same sound; the rest keep their order
        private SoundRequest TakeJoined()
        {
            SoundRequest next = ring[head];
            head = (head + 1) % ring.Length;
            Count--;
            int kept = 0;
            for (int i = 0; i < Count; i++)
            {
                SoundRequest other = Waiting(i);
                if (other.Sound != next.Sound) ring[(head + kept++) % ring.Length] = other;
                else if (other.Volume > next.Volume) next = other;
            }
            Count = kept;
            return next;
        }
    }
}
