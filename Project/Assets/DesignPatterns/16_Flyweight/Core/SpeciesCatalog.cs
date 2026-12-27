using System.Collections.Generic;

namespace DesignPatterns.D16_Flyweight
{
    /// <summary>Factory: builds each species once and hands the same object to everyone.</summary>
    public sealed class SpeciesCatalog
    {
        private readonly Dictionary<string, TreeSpecies> species = new Dictionary<string, TreeSpecies>();

        public TreeSpecies Get(string name)
        {
            if (!species.TryGetValue(name, out TreeSpecies found))
                species[name] = found = new TreeSpecies(name, ColourOf(name));
            return found;
        }

        public static int ColourOf(string name) => name == "oak" ? 0x5E9C3F : name == "pine" ? 0x2F6B4F : 0xB5C94C;
    }
}
