using System.Collections.Generic;

namespace DesignPatterns.D16_Flyweight
{
    public sealed class NaiveForest
    {
        private readonly List<NaiveTree> trees = new List<NaiveTree>();

        public IReadOnlyList<NaiveTree> Trees => trees;

        public NaiveTree Plant(string name, float x, float z, float scale)
        {
            var tree = new NaiveTree(name, x, z, scale);
            trees.Add(tree);
            return tree;
        }

        public int OutlineBytes()
        {
            var seen = new HashSet<float[]>();
            int bytes = 0;
            foreach (NaiveTree tree in trees)
                if (seen.Add(tree.Outline)) bytes += tree.Outline.Length * sizeof(float);
            return bytes;
        }
    }
}
