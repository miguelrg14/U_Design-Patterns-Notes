namespace DesignPatterns.D26_TemplateMethod
{
    /// <summary>One thing the boss does, and for how long.</summary>
    public sealed class TurnStep
    {
        public const string Telegraph = "telegraph";
        public const string Recover = "recover";

        public readonly string Name;
        public readonly float Seconds;

        public TurnStep(string name, float seconds)
        {
            Name = name;
            Seconds = seconds;
        }
    }
}
