using System.Collections.Generic;

namespace DesignPatterns.D16_Flyweight
{
    public sealed class Forest
    {
        private readonly List<PlantedTree> trees = new List<PlantedTree>();

        public IReadOnlyList<PlantedTree> Trees => trees;

        public PlantedTree Plant(TreeSpecies species, float x, float z, float scale)
        {
            var tree = new PlantedTree(x, z, scale, species);
            trees.Add(tree);
            return tree;
        }

        /// <summary>Counts each outline once, however many trees point at it.</summary>
        public int OutlineBytes()
        {
            var seen = new HashSet<IReadOnlyList<float>>();
            int bytes = 0;
            foreach (PlantedTree tree in trees)
                if (seen.Add(tree.Species.Outline)) bytes += tree.Species.Outline.Count * sizeof(float);
            return bytes;
        }
    }
}
