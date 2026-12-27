namespace DesignPatterns.D11_Adapter
{
    /// <summary>Turn and throttle, both from -1 to 1.</summary>
    public readonly struct Steering
    {
        public readonly float Turn;
        public readonly float Throttle;

        public Steering(float turn, float throttle)
        {
            Turn = turn;
            Throttle = throttle;
        }
    }
}
