namespace DesignPatterns.D24_State
{
    /// <summary>One class with a flag per behaviour; nothing stops two from being on.</summary>
    public sealed class NaiveGuard
    {
        private float searchLeft;

        public bool IsPatrolling { get; private set; } = true;
        public bool IsChasing { get; private set; }
        public bool IsSearching { get; private set; }

        public int ActiveFlags => (IsPatrolling ? 1 : 0) + (IsChasing ? 1 : 0) + (IsSearching ? 1 : 0);

        public void Tick(float dt, bool seesThief)
        {
            if (seesThief)
            {
                IsPatrolling = false;
                IsChasing = true; // IsSearching is never cleared here
            }
            else if (IsChasing)
            {
                IsChasing = false;
                IsSearching = true;
                searchLeft = Searching.Seconds;
            }
            else if (IsSearching)
            {
                searchLeft -= dt;
                if (searchLeft > 0f) return;
                IsSearching = false;
                IsPatrolling = true;
            }
        }
    }
}
