namespace DesignPatterns.D18_ChainOfResponsibility
{
    /// <summary>While open, E or Esc dismisses the line of dialogue.</summary>
    public sealed class DialogueBox : InputLayer
    {
        public bool IsOpen { get; set; }

        protected override bool TryHandle(GameKey key)
        {
            if (!IsOpen || key == GameKey.F9) return false;
            IsOpen = false;
            return true;
        }
    }
}
