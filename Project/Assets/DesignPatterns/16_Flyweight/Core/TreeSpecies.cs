using System;
using System.Collections.Generic;

namespace DesignPatterns.D16_Flyweight
{
    /// <summary>Flyweight: what every tree of a species has in common, and nothing that can change.</summary>
    public sealed class TreeSpecies
    {
        public string Name { get; }
        public int ColourCode { get; }
        public IReadOnlyList<float> Outline { get; }

        internal TreeSpecies(string name, int colourCode)
        {
            Name = name;
            ColourCode = colourCode;
            Outline = Array.AsReadOnly(Outlines.Build(name));
        }
    }
}
