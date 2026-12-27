using System.Collections.Generic;

namespace DesignPatterns.D09_Prototype
{
    public class NaiveSlime
    {
        private int rage;

        public int Size { get; set; }
        public List<string> Effects { get; set; } = new List<string>();
        public int Damage => Size * (1 + rage);

        public void Hit()
        {
            rage++;
            if (Size > 1) Size--;
        }
    }
}
