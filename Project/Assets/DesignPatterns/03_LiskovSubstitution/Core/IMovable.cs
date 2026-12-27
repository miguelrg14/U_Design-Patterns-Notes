namespace DesignPatterns.D03_LiskovSubstitution
{
    /// <summary>
    /// Contract: Advance with a positive amount raises Position by that amount, up to the track end.
    /// </summary>
    public interface IMovable
    {
        float Position { get; }

        void Advance(float metres);
    }
}
