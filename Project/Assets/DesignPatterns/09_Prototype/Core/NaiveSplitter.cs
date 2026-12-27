namespace DesignPatterns.D09_Prototype
{
    /// <summary>Copies from outside, so it only gets what it can see and names.</summary>
    public sealed class NaiveSplitter
    {
        public NaiveSlime Copy(NaiveSlime slime)
        {
            return new NaiveSlime
            {
                Size = slime.Size,
                Effects = slime.Effects
            };
        }
    }
}
