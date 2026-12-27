using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D16_Flyweight
{
    /// <summary>Thousands of trees of three species, and the memory their outlines take.</summary>
    public sealed partial class FlyweightDemo : DemoBase
    {
        private const int MaxTrees = 5000;
        private const float BarHeight = 4f;
        private const float BarX = 4.4f;

        private static readonly string[] speciesNames = { "oak", "pine", "birch" };
        private static readonly string[] choices = { "mixed", "oak", "pine", "birch" };
        private static readonly PrimitiveType[] crownTypes = { PrimitiveType.Sphere, PrimitiveType.Capsule, PrimitiveType.Sphere };
        // Width and height of the crown of a full grown tree
        private static readonly Vector2[] crownSizes = { new Vector2(0.42f, 0.38f), new Vector2(0.26f, 0.52f), new Vector2(0.24f, 0.44f) };
        private static readonly Color[] trunkColors = { DemoUI.Hex(0x7A5433), DemoUI.Hex(0x5C3F2A), DemoUI.Hex(0xD9D6C8) };
        private static readonly Color barColor = DemoUI.Hex(0x6ECDA5);
        private static readonly Color heavyColor = DemoUI.Hex(0xE0533D);

        private readonly List<Matrix4x4>[] trunks = { new List<Matrix4x4>(), new List<Matrix4x4>(), new List<Matrix4x4>() };
        private readonly List<Matrix4x4>[] crowns = { new List<Matrix4x4>(), new List<Matrix4x4>(), new List<Matrix4x4>() };
        private SpeciesCatalog catalog;
        private Forest forest;
        private NaiveForest naive;
        private System.Random random;
        private Transform bar;
        private int choice;

        protected override void Build(DemoMode mode)
        {
            bool with = mode == DemoMode.With;
            catalog = with ? new SpeciesCatalog() : null;
            forest = with ? new Forest() : null;
            naive = with ? null : new NaiveForest();
            random = new System.Random(16);

            Stage.Add(PrimitiveType.Cube, new Vector3(0.1f, -0.2f, 0f), new Vector3(10f, 0.4f, 8.6f), DemoUI.Hex(0x3B4A34));
            Stage.Add(PrimitiveType.Cube, new Vector3(-0.8f, 0.01f, 0.3f), new Vector3(7.6f, 0.02f, 6.8f), DemoUI.Hex(0x4A5A3C));

            for (int i = 0; i < 3; i++)
            {
                trunks[i].Clear();
                crowns[i].Clear();
                Stage.Crowd(PrimitiveType.Cylinder, trunkColors[i], trunks[i]);
                Stage.Crowd(crownTypes[i], DemoUI.Hex(SpeciesCatalog.ColourOf(speciesNames[i])), crowns[i]);
                AddSample(i);
            }

            Stage.Add(PrimitiveType.Cube, new Vector3(BarX, 0.05f, 0f), new Vector3(0.9f, 0.1f, 0.9f), DemoUI.Hex(0x565C6B));
            bar = Stage.Add(PrimitiveType.Cube, Vector3.zero, Vector3.one, barColor);
            Stage.Frame(new Vector3(0.1f, 0.8f, -0.2f), 7.6f, 40f);
            ShowMemory();
        }

        protected override void DrawControls()
        {
            Choice("Species", choice, choices, value => choice = value);
            Button("Plant 100", () => Plant(100), Count() < MaxTrees);
            Button("Plant 1000", () => Plant(1000), Count() < MaxTrees);
        }

        protected override void Showcase()
        {
            choice = 0;
            Plant(1000);
            Stage.After(0.8f, () => Plant(1000));
        }

        private void Plant(int amount)
        {
            amount = Mathf.Min(amount, MaxTrees - Count());
            if (amount <= 0) return;

            for (int i = 0; i < amount; i++)
            {
                int species = choice == 0 ? i % 3 : choice - 1;
                float x = (float)random.NextDouble() * 7.4f - 4.5f;
                float z = (float)random.NextDouble() * 6.6f - 3f;
                float scale = 0.5f + (float)random.NextDouble() * 0.45f;
                if (Mode == DemoMode.With) forest.Plant(catalog.Get(speciesNames[species]), x, z, scale);
                else naive.Plant(speciesNames[species], x, z, scale);
                Draw(species, x, z, scale);
            }

            if (Mode == DemoMode.With)
            {
                Flash(catalog);
                Flash(forest);
                Flash(forest.Trees[forest.Trees.Count - 1]);
                Flash(forest.Trees[forest.Trees.Count - 1].Species);
            }
            else
            {
                Flash(naive);
                Flash(naive.Trees[naive.Trees.Count - 1]);
            }
            ShowMemory();
            Log("planted " + amount + ": " + Count() + " trees, " + Kilobytes() + " KB of outlines",
                Mode == DemoMode.With ? LogKind.Good : LogKind.Bad);
        }

        private int Count() => Mode == DemoMode.With ? forest.Trees.Count : naive.Trees.Count;

        private int Kilobytes() => (Mode == DemoMode.With ? forest.OutlineBytes() : naive.OutlineBytes()) / 1024;

        private void Draw(int species, float x, float z, float scale)
        {
            Vector2 crown = crownSizes[species];
            // Cylinder and capsule meshes are two units tall
            float crownHeight = crownTypes[species] == PrimitiveType.Capsule ? crown.y * 0.5f : crown.y;
            trunks[species].Add(Matrix4x4.TRS(new Vector3(x, 0.12f * scale, z), Quaternion.identity,
                new Vector3(0.08f, 0.12f, 0.08f) * scale));
            crowns[species].Add(Matrix4x4.TRS(new Vector3(x, (0.2f + crown.y * 0.5f) * scale, z), Quaternion.identity,
                new Vector3(crown.x, crownHeight, crown.x) * scale));
        }

        // One large tree of each species along the near edge
        private void AddSample(int species)
        {
            float x = -3.4f + species * 2.6f;
            const float z = -3.75f;
            Vector2 crown = crownSizes[species] * 1.8f;
            float height = crownTypes[species] == PrimitiveType.Capsule ? crown.y * 0.5f : crown.y;
            Stage.Add(PrimitiveType.Cylinder, new Vector3(x, 0.22f, z), new Vector3(0.16f, 0.22f, 0.16f), trunkColors[species]);
            Stage.Add(crownTypes[species], new Vector3(x, 0.4f + crown.y * 0.5f, z), new Vector3(crown.x, height, crown.x),
                DemoUI.Hex(SpeciesCatalog.ColourOf(speciesNames[species])), speciesNames[species]);
        }

        private void ShowMemory()
        {
            int kilobytes = Kilobytes();
            float height = Mathf.Max(0.05f, BarHeight * kilobytes / MaxTrees);
            bar.localScale = new Vector3(0.6f, height, 0.6f);
            bar.position = new Vector3(BarX, 0.1f + height * 0.5f, 0f);
            bool heavy = kilobytes > speciesNames.Length;
            Stage.Tint(bar, heavy ? heavyColor : barColor);
            Stage.SetLabel(bar, "outlines " + kilobytes + " KB");
            Metric("outline memory", kilobytes + " KB", heavy);
            Metric("trees", Count().ToString());
        }
    }
}
