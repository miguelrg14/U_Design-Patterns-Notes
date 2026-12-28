using System;
using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D34_DoubleBuffer
{
    /// <summary>A grass field on fire, seen from above.</summary>
    public sealed partial class DoubleBufferDemo : DemoBase
    {
        private const int Size = 17;
        private const int Middle = Size / 2;
        private const float CellSize = 0.5f;
        private const float SmallSize = 0.16f;
        private const float FieldX = -1.7f;
        private const float BoardX = 4.4f;
        private const float RunSeconds = 0.6f;

        private static readonly Color earthColor = DemoUI.Hex(0x2A2F2A);
        private static readonly Color boardColor = DemoUI.Hex(0x10131B);
        private static readonly Color fireColor = DemoUI.Hex(0xF07A2A);
        private static readonly Color flameColor = DemoUI.Hex(0xFFD24A);
        private static readonly Color ashColor = DemoUI.Hex(0x55515A);
        private static readonly Color waterColor = DemoUI.Hex(0x3C78B4);
        private static readonly Color grassColor = DemoUI.Hex(0x4C8A45);
        private static readonly Color lightGrassColor = DemoUI.Hex(0x63A24E);
        private static readonly Color trunkColor = DemoUI.Hex(0x6B4A32);
        private static readonly Color leafColor = DemoUI.Hex(0x2F6B45);
        private static readonly Color stoneColor = DemoUI.Hex(0x7D8088);
        private static readonly Color currentColor = DemoUI.Hex(0xF2C14E);
        private static readonly Color nextColor = DemoUI.Hex(0x6E9BCD);
        private static readonly Color[] smallColors = { grassColor, fireColor, ashColor, waterColor };
        private static readonly int[] pond = { 29, 30, 31, 47, 48, 223, 240, 241 };

        private readonly Transform[] tiles = new Transform[Size * Size];
        private readonly Color[] greens = new Color[Size * Size];
        private readonly Cell[] shown = new Cell[Size * Size];
        private readonly List<Matrix4x4> flames = new List<Matrix4x4>();
        private readonly List<Matrix4x4> tips = new List<Matrix4x4>();
        private readonly List<Matrix4x4>[][] boards = new List<Matrix4x4>[2][];
        private IFireField field;
        // Stepped with the same clicks: it says what the rule gives when nobody reads half-made state
        private FireField rule;
        private IReadOnlyList<Cell> firstArray;
        private Transform currentMark, nextMark;
        private int steps;
        private float sinceStep;
        private bool running;

        protected override void Build(DemoMode mode)
        {
            field = mode == DemoMode.With ? (IFireField)new FireField(Size) : new NaiveFireField(Size);
            rule = new FireField(Size);
            firstArray = (field as FireField)?.Current;
            steps = 0;
            sinceStep = 0f;
            running = false;
            foreach (int index in pond) Set(index, Cell.Water);
            Set(Middle * Size + Middle, Cell.Burning);

            BuildScene(mode);
            Refresh();
            Stage.Frame(new Vector3(-0.2f, 0f, 0f), 9.8f, 45f);
        }

        protected override void Tick(float dt)
        {
            if (!running) return;
            sinceStep += dt;
            if (sinceStep >= RunSeconds) Step();
        }

        protected override void DrawControls()
        {
            Button("Step", Step);
            Toggle("Run", running, value => running = value);
            GUILayout.Label("Click a grass cell to light it.");
        }

        protected override void OnGroundClick(Vector3 point)
        {
            int x = Mathf.RoundToInt((point.x - FieldX) / CellSize) + Middle;
            int y = Middle - Mathf.RoundToInt(point.z / CellSize);
            if (x < 0 || x >= Size || y < 0 || y >= Size || field[y * Size + x] != Cell.Grass) return;
            Set(y * Size + x, Cell.Burning);
            Flash(nameof(DoubleBufferDemo));
            Flash(nameof(Cell));
            Log("Lit cell " + x + ", " + y);
            Refresh();
        }

        protected override void Showcase()
        {
            for (int i = 0; i < 4; i++) Stage.After(0.5f + 0.6f * i, Step);
        }

        private void Set(int index, Cell cell)
        {
            field[index] = cell;
            rule[index] = cell;
        }

        private void Step()
        {
            sinceStep = 0f;
            field.Step();
            rule.Step();
            steps++;
            Flash(nameof(DoubleBufferDemo));
            Flash(field);
            Flash(nameof(FireRules));
            Flash(nameof(Cell));
            Refresh();
        }

        private void Refresh()
        {
            int burning = 0, expected = 0, right = 0, left = 0;
            flames.Clear();
            tips.Clear();
            for (int i = 0; i < tiles.Length; i++)
            {
                Cell cell = field[i];
                if (rule[i] == Cell.Burning) expected++;
                if (cell == Cell.Burning)
                {
                    burning++;
                    Vector3 at = Place(i);
                    flames.Add(Matrix4x4.TRS(at + Vector3.up * 0.22f, Quaternion.identity, new Vector3(0.3f, 0.24f, 0.3f)));
                    tips.Add(Matrix4x4.TRS(at + Vector3.up * 0.5f, Quaternion.identity, Vector3.one * 0.17f));
                }
                if (cell == Cell.Burning || cell == Cell.Ash)
                {
                    right = Math.Max(right, i % Size - Middle);
                    left = Math.Max(left, Middle - i % Size);
                }
                // Untouched cells keep their tint
                if (cell == shown[i]) continue;
                shown[i] = cell;
                Stage.Tint(tiles[i], CellColor(i, cell));
            }
            ShowBoards();
            Metric("steps", steps.ToString());
            Metric("burning / by the rule", burning + " / " + expected, burning != expected);
            Metric("reach right / left", right + " / " + left, right != left);
        }

        private Color CellColor(int index, Cell cell) =>
            cell == Cell.Grass ? greens[index] : smallColors[(int)cell];

        private void ShowBoards()
        {
            var both = field as FireField;
            if (both == null)
            {
                Fill(0, i => field[i]);
                return;
            }
            // Each board stays with one array; the name plates move when the references swap
            bool swapped = !ReferenceEquals(both.Current, firstArray);
            IReadOnlyList<Cell> first = swapped ? both.Next : both.Current;
            IReadOnlyList<Cell> second = swapped ? both.Current : both.Next;
            Fill(0, i => first[i]);
            Fill(1, i => second[i]);
            Stage.Move(currentMark, Mark(swapped ? 1 : 0), 0.3f);
            Stage.Move(nextMark, Mark(swapped ? 0 : 1), 0.3f);
        }

        private void Fill(int board, Func<int, Cell> read)
        {
            foreach (List<Matrix4x4> list in boards[board]) list.Clear();
            for (int i = 0; i < Size * Size; i++)
            {
                var at = new Vector3(BoardX + (i % Size - Middle) * SmallSize, 0f,
                    BoardZ(board) + (Middle - i / Size) * SmallSize);
                boards[board][(int)read(i)].Add(Matrix4x4.TRS(at, Quaternion.identity, new Vector3(0.14f, 0.08f, 0.14f)));
            }
        }

        private static float BoardZ(int board) => board == 0 ? 2f : -2f;

        private static Vector3 Mark(int board) => new Vector3(BoardX, 0.05f, BoardZ(board) + 1.6f);

        private static Vector3 Place(int index) =>
            new Vector3(FieldX + (index % Size - Middle) * CellSize, 0f, (Middle - index / Size) * CellSize);

        private void BuildScene(DemoMode mode)
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(-0.2f, -0.25f, 0f), new Vector3(12.8f, 0.2f, 9.6f), earthColor);
            var random = new System.Random(34);
            for (int i = 0; i < tiles.Length; i++)
            {
                greens[i] = Color.Lerp(grassColor, lightGrassColor, (float)random.NextDouble());
                tiles[i] = Stage.Add(PrimitiveType.Cube, Place(i) + Vector3.down * 0.08f,
                    new Vector3(0.46f, 0.14f, 0.46f), greens[i]);
                shown[i] = Cell.Grass;
            }

            // Trees on the left, stones between the field and the boards
            for (int i = 0; i < 5; i++)
            {
                var at = new Vector3(-6.35f + 0.1f * (i % 2), 0f, 3.6f - 1.8f * i);
                Stage.Add(PrimitiveType.Cylinder, at + Vector3.up * 0.2f, new Vector3(0.18f, 0.3f, 0.18f), trunkColor);
                Stage.Add(PrimitiveType.Sphere, at + Vector3.up * 0.75f, Vector3.one * 0.6f, leafColor);
                Stage.Add(PrimitiveType.Sphere, new Vector3(2.75f, -0.05f, 3.2f - 1.7f * i),
                    new Vector3(0.3f, 0.25f, 0.3f), stoneColor);
            }

            int count = mode == DemoMode.With ? 2 : 1;
            for (int board = 0; board < count; board++)
            {
                Stage.Add(PrimitiveType.Cube, new Vector3(BoardX, -0.1f, BoardZ(board)),
                    new Vector3(Size * SmallSize + 0.2f, 0.1f, Size * SmallSize + 0.2f), boardColor);
                boards[board] = new List<Matrix4x4>[smallColors.Length];
                for (int c = 0; c < smallColors.Length; c++)
                {
                    boards[board][c] = new List<Matrix4x4>();
                    Stage.Crowd(PrimitiveType.Cube, smallColors[c], boards[board][c]);
                }
            }
            Stage.Crowd(PrimitiveType.Capsule, fireColor, flames);
            Stage.Crowd(PrimitiveType.Sphere, flameColor, tips);

            currentMark = Stage.Add(PrimitiveType.Cube, Mark(0), new Vector3(1.2f, 0.12f, 0.25f), currentColor,
                mode == DemoMode.With ? "current" : "the only array");
            if (mode == DemoMode.With)
                nextMark = Stage.Add(PrimitiveType.Cube, Mark(1), new Vector3(1.2f, 0.12f, 0.25f), nextColor, "next");
        }
    }
}
