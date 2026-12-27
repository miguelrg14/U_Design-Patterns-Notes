using System.Collections.Generic;

namespace DesignPatterns.D09_Prototype
{
    /// <summary>Registry of named prototypes.</summary>
    public sealed class SlimeShelf
    {
        private readonly Dictionary<string, Slime> prototypes = new Dictionary<string, Slime>();

        // A copy goes on the shelf, so later changes to the original do not reach it
        public void Store(string name, Slime slime) => prototypes[name] = slime.Clone();

        public Slime Spawn(string name) => prototypes[name].Clone();
    }
}
