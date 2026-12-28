namespace DesignPatterns.D34_DoubleBuffer
{
    /// <summary>A square field, stored row by row.</summary>
    public interface IFireField
    {
        Cell this[int index] { get; set; }

        void Step();
    }
}
