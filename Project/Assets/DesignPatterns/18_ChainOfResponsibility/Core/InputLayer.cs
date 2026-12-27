namespace DesignPatterns.D18_ChainOfResponsibility
{
    /// <summary>Handler: takes the key or passes it to the next layer.</summary>
    public abstract class InputLayer
    {
        private InputLayer next;

        public InputLayer SetNext(InputLayer layer)
        {
            next = layer;
            return layer;
        }

        public KeyResult Handle(GameKey key)
        {
            var result = new KeyResult();
            Handle(key, result);
            return result;
        }

        protected abstract bool TryHandle(GameKey key);

        private void Handle(GameKey key, KeyResult result)
        {
            result.Seen.Add(this);
            if (TryHandle(key)) result.HandledBy = this;
            else next?.Handle(key, result);
        }
    }
}
