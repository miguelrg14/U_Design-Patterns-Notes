namespace DesignPatterns.D03_LiskovSubstitution
{
    /// <summary>Wanted the base class for everything but the walking.</summary>
    public sealed class NaiveTurret : NaiveWalker
    {
        public override void Advance(float metres) { }
    }
}
