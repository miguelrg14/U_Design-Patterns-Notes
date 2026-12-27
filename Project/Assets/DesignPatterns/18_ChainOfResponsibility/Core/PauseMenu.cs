namespace DesignPatterns.D18_ChainOfResponsibility
{
    /// <summary>While open, E presses Resume and Esc closes it.</summary>
    public sealed class PauseMenu : InputLayer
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
