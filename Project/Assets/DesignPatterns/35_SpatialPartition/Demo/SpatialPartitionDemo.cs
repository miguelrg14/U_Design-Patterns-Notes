using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D35_SpatialPartition
{
    /// <summary>Fireflies light up when another one is close.</summary>
    public sealed partial class SpatialPartitionDemo : DemoBase
    {
        private const float Radius = 0.32f;
        private const int StepsPerSecond = 30;
        private const float StepSeconds = 1f / StepsPerSecond;
        // 719,400 checks take tens of milliseconds, so this case searches on one step in three
        private const int SlowCount = 1200, SlowEvery = 3;
        // Counted at one fixed step, so that both modes compare the same positions
        private const int CompareStep = 60;
        private const float Half = Meadow.Size * 0.5f;

        private static readonly string pairsName = "pairs near at step " + CompareStep;
        private static readonly int[] counts = { 100, 300, 600, 1200 };
        private static readonly string[] countNames = { "100", "300", "600", "1200" };
        private static readonly Color grassColor = DemoUI.Hex(0x1F2E2A);
        private static readonly Color cellColor = DemoUI.Hex(0x3C5A50);
        private static readonly Color blockColor = DemoUI.Hex(0x3F7F8C);
        private static readonly Color nearColor = DemoUI.Hex(0xF5E663);
        private static readonly Color aloneColor = DemoUI.Hex(0x66739A);
        private static readonly Color lineColor = DemoUI.Hex(0xC9785A);
        private static readonly Color markedColor = DemoUI.Hex(0xFF5D8F);
        private static readonly Color woodColor = DemoUI.Hex(0x6B5138);
        private static readonly Color bushColor = DemoUI.Hex(0x35603F);

        private readonly List<Matrix4x4> near = new List<Matrix4x4>();
        private readonly List<Matrix4x4> alone = new List<Matrix4x4>();
        private readonly List<Matrix4x4> lines = new List<Matrix4x4>();
        private readonly Transform[] block = new Transform[9];
        private Meadow meadow;
        private NeighbourSearch search;
        private GridSearch grid;
        private Transform marked;
        private int choice = 2;
        private float sinceStep;
        private int steps, every;

        protected override void Build(DemoMode mode)
        {
            meadow = new Meadow(counts[choice], 35);
            grid = mode == DemoMode.With ? new GridSearch(Radius) : null;
            search = grid != null ? (NeighbourSearch)grid : new NaiveSearch(Radius);
            sinceStep = 0f;
            steps = 0;
            every = grid == null && counts[choice] == SlowCount ? SlowEvery : 1;
            if (every > 1) Log("All pairs of " + SlowCount + " is slow: " + StepsPerSecond / every + " passes a second", LogKind.Bad);

            BuildScene();
            Stage.Crowd(PrimitiveType.Cube, lineColor, lines);
            Stage.Crowd(PrimitiveType.Sphere, nearColor, near);
            Stage.Crowd(PrimitiveType.Sphere, aloneColor, alone);
            marked = Stage.Add(PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.28f, markedColor);
            Stage.Frame(new Vector3(0f, 0f, 0f), 8.6f, 45f);
            Pass();
            Draw();
        }

        protected override void Tick(float dt)
        {
            sinceStep += dt;
            if (sinceStep < StepSeconds) return;
            // A slow frame runs one step only, so that it does not have to catch up
            sinceStep = Mathf.Min(sinceStep - StepSeconds, StepSeconds);
            meadow.Step(StepSeconds);
            if (++steps % every == 0) Pass();
            Draw();
        }

        protected override void DrawControls()
        {
            Choice("Fireflies", choice, countNames, value =>
            {
                choice = value;
                Rebuild();
            });
        }

        protected override void Showcase()
        {
            choice = 2;
            Rebuild();
        }

        private void Pass()
        {
            search.Find(meadow.Movers);
            Flash(meadow);
            Flash(nameof(NeighbourSearch));
            Flash(search);
            Flash(nameof(Mover));

            int count = meadow.Movers.Count;
            Metric("fireflies", count.ToString());
            Metric("passes per second", (StepsPerSecond / every).ToString(), every > 1);
            Metric("checks per pass", search.Checks.ToString("N0"), Mode == DemoMode.Without);
            Metric("checks of the marked", search.Compared.Count.ToString("N0"), Mode == DemoMode.Without);
            if (steps == 0) Metric(pairsName, "-");
            else if (steps == CompareStep) Metric(pairsName, search.Pairs.Count.ToString("N0"));
        }

        private void Draw()
        {
            near.Clear();
            alone.Clear();
            lines.Clear();
            Mover watched = meadow.Movers[search.Marked];
            foreach (Mover mover in meadow.Movers)
            {
                if (mover == watched) continue;
                (mover.Near ? near : alone).Add(Matrix4x4.TRS(Place(mover, 0.14f), Quaternion.identity,
                    Vector3.one * (mover.Near ? 0.13f : 0.1f)));
            }
            Vector3 from = Place(watched, 0.05f);
            foreach (int other in search.Compared)
            {
                Vector3 along = Place(meadow.Movers[other], 0.05f) - from;
                if (along == Vector3.zero) continue;
                lines.Add(Matrix4x4.TRS(from + along * 0.5f, Quaternion.LookRotation(along),
                    new Vector3(0.012f, 0.012f, along.magnitude)));
            }
            marked.position = Place(watched, 0.2f);
            Stage.SetLabel(marked, search.Compared.Count + " checks");
            if (grid != null) TintBlock(watched);
        }

        private void TintBlock(Mover watched)
        {
            int column = grid.CellOf(watched.X), row = grid.CellOf(watched.Z);
            float size = grid.CellSize;
            for (int i = 0; i < block.Length; i++)
            {
                int x = column + i % 3 - 1, z = row + i / 3 - 1;
                bool inside = x >= 0 && z >= 0 && x < grid.Cells && z < grid.Cells;
                block[i].localScale = inside ? new Vector3(size * 0.92f, 0.01f, size * 0.92f) : Vector3.zero;
                block[i].position = new Vector3((x + 0.5f) * size - Half, 0.01f, (z + 0.5f) * size - Half);
            }
        }

        private static Vector3 Place(Mover mover, float height) => new Vector3(mover.X - Half, height, mover.Z - Half);

        private void BuildScene()
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.2f, 0f), new Vector3(10.7f, 0.4f, 10.7f), grassColor);
            if (grid != null)
            {
                for (int i = 0; i <= grid.Cells; i++)
                {
                    float at = i * grid.CellSize - Half;
                    Stage.Line(new Vector3(at, 0f, -Half), new Vector3(at, 0f, Half), cellColor, 0.015f);
                    Stage.Line(new Vector3(-Half, 0f, at), new Vector3(Half, 0f, at), cellColor, 0.015f);
                }
                for (int i = 0; i < block.Length; i++)
                    block[i] = Stage.Add(PrimitiveType.Cube, Vector3.zero, Vector3.zero, blockColor);
            }

            const float edge = Half + 0.2f;
            for (int side = -1; side <= 1; side += 2)
            {
                Stage.Line(new Vector3(side * edge, 0.25f, -edge), new Vector3(side * edge, 0.25f, edge), woodColor, 0.06f);
                Stage.Line(new Vector3(-edge, 0.25f, side * edge), new Vector3(edge, 0.25f, side * edge), woodColor, 0.06f);
                for (int i = -3; i <= 3; i++)
                {
                    float at = i * edge / 3f;
                    Stage.Add(PrimitiveType.Cube, new Vector3(side * edge, 0.17f, at), new Vector3(0.12f, 0.36f, 0.12f), woodColor);
                    Stage.Add(PrimitiveType.Cube, new Vector3(at, 0.17f, side * edge), new Vector3(0.12f, 0.36f, 0.12f), woodColor);
                }
                Stage.Add(PrimitiveType.Sphere, new Vector3(side * 5.6f, 0.1f, 4.6f), new Vector3(0.8f, 0.9f, 0.8f), bushColor);
                Stage.Add(PrimitiveType.Sphere, new Vector3(side * 5.6f, 0f, 3.9f), Vector3.one * 0.5f, bushColor);
            }
        }
    }
}
