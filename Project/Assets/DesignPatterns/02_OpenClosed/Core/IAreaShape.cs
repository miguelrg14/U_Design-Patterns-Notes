namespace DesignPatterns.D02_OpenClosed
{
    public interface IAreaShape
    {
        /// <summary>Offsets are in tiles from the centre of the area.</summary>
        bool Covers(int dx, int dy);
    }
}
