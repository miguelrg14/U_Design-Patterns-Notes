namespace DesignPatterns.D18_ChainOfResponsibility
{
    /// <summary>E uses the door; Esc asks for the pause menu.</summary>
    public sealed class Gameplay : InputLayer
    {
        private readonly PauseMenu menu;

        public Gameplay(PauseMenu menu) => this.menu = menu;

        public bool DoorOpen { get; private set; }

        protected override bool TryHandle(GameKey key)
        {
            if (key == GameKey.E) DoorOpen = !DoorOpen;
            else if (key == GameKey.Escape) menu.IsOpen = true;
            else return false;
            return true;
        }
    }
}
