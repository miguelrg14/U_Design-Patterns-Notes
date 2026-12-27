using System.Collections.Generic;

namespace DesignPatterns.D18_ChainOfResponsibility
{
    /// <summary>Offers every key to every layer, so each one that is open reacts.</summary>
    public sealed class NaiveKeyRouter
    {
        private readonly InputLayer[] layers;

        public NaiveKeyRouter(params InputLayer[] layers) => this.layers = layers;

        public IReadOnlyList<InputLayer> Send(GameKey key)
        {
            var reacted = new List<InputLayer>();
            foreach (InputLayer layer in layers)
                if (layer.Handle(key).HandledBy != null) reacted.Add(layer);
            return reacted;
        }
    }
}
