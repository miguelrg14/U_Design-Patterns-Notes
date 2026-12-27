using System.Collections.Generic;

namespace DesignPatterns.D09_Prototype
{
    /// <summary>Prototype: the object itself knows how to copy all of its state.</summary>
    public class Slime
    {
        private readonly List<string> effects;
        private int rage;

        public Slime(int size)
        {
            Size = size;
            effects = new List<string>();
        }

        protected Slime(Slime source)
        {
            Size = source.Size;
            rage = source.rage;
            effects = new List<string>(source.effects);
        }

        public int Size { get; private set; }
        public int Damage => Size * (1 + rage);
        public IReadOnlyList<string> Effects => effects;

        /// <summary>A hit makes it smaller and angrier.</summary>
        public void Hit()
        {
            rage++;
            if (Size > 1) Size--;
        }

        public void AddEffect(string effect)
        {
            if (!effects.Contains(effect)) effects.Add(effect);
        }

        // The return type stays Slime: Unity's C# has no covariant returns
        public virtual Slime Clone() => new Slime(this);
    }
}
