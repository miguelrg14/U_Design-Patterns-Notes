using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D02_OpenClosed
{
    /// <summary>A spell previews its area on the floor, then hits it.</summary>
    public sealed partial class OpenClosedDemo : DemoBase
    {
        private static readonly string[] shapeNames = { "Square", "Cross", "Ring" };
        private static readonly Color groundColor = DemoUI.Hex(0x232838);
        private static readonly Color tileColor = DemoUI.Hex(0x3A4258);
        private static readonly Color otherTileColor = DemoUI.Hex(0x434C66);
        private static readonly Color previewColor = DemoUI.Hex(0xE8C45A);
        private static readonly Color hitColor = DemoUI.Hex(0xE0533D);
        private static readonly Color enemyColor = DemoUI.Hex(0x6FAE5C);
        private static readonly Color hurtColor = DemoUI.Hex(0xF08A78);
        private static readonly int[,] enemyTiles = { { 2, 2 }, { 6, 3 }, { 4, 6 }, { 2, 5 }, { 5, 4 }, { 4, 2 }, { 7, 7 }, { 1, 7 } };

        private readonly Transform[,] tiles = new Transform[AreaAttack.Size, AreaAttack.Size];
        private readonly List<Transform>[] enemies = new List<Transform>[AreaAttack.Size * AreaAttack.Size];
        private AreaAttack attack;
        private NaiveAreaAttack naive;
        private IAreaShape[] shapes;
        private Transform orb;
        private int selected;

        protected override void Build(DemoMode mode)
        {
            bool with = mode == DemoMode.With;
            attack = with ? new AreaAttack() : null;
            naive = with ? null : new NaiveAreaAttack();
            shapes = with ? new IAreaShape[] { new SquareArea(1), new CrossArea(2), new RingArea(2) } : null;

            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.3f, 0f), new Vector3(10f, 0.2f, 10f), groundColor);
            for (int y = 0; y < AreaAttack.Size; y++)
                for (int x = 0; x < AreaAttack.Size; x++)
                    tiles[x, y] = Stage.Add(PrimitiveType.Cube, At(x, y, -0.1f), new Vector3(0.92f, 0.2f, 0.92f), TileColor(x, y));
            for (int i = 0; i < 4; i++)
            {
                var corner = new Vector3(i % 2 * 9.8f - 4.9f, 0.4f, i / 2 * 9.8f - 4.9f);
                Stage.Add(PrimitiveType.Cylinder, corner, new Vector3(0.4f, 0.6f, 0.4f), otherTileColor);
                Stage.Add(PrimitiveType.Sphere, corner + Vector3.up * 0.8f, Vector3.one * 0.45f, previewColor);
            }

            System.Array.Clear(enemies, 0, enemies.Length);
            for (int i = 0; i < enemyTiles.GetLength(0); i++)
            {
                int x = enemyTiles[i, 0], y = enemyTiles[i, 1];
                enemies[y * AreaAttack.Size + x] = new List<Transform>
                {
                    Stage.Add(PrimitiveType.Capsule, At(x, y, 0.35f), new Vector3(0.5f, 0.35f, 0.5f), enemyColor),
                    Stage.Add(PrimitiveType.Sphere, At(x, y, 0.85f), Vector3.one * 0.38f, enemyColor)
                };
            }

            Stage.Add(PrimitiveType.Capsule, At(4, 4, 0.55f), new Vector3(0.6f, 0.55f, 0.6f), DemoUI.Hex(0x5B7FD6));
            Stage.Add(PrimitiveType.Sphere, At(4, 4, 1.3f), Vector3.one * 0.4f, DemoUI.Hex(0xE8B894));
            orb = Stage.Add(PrimitiveType.Sphere, At(4, 4, 1.75f), Vector3.one * 0.3f, previewColor, "caster");

            Stage.Frame(new Vector3(0f, 0f, 0.35f), 8.2f, 48f);
            Metric("previewed / hit", "0 / 0");
        }

        protected override void DrawControls()
        {
            Choice("Shape", selected, shapeNames, Select);
            Button("Preview", Preview);
            Button("Cast", Cast);
        }

        protected override void Showcase()
        {
            Select(2);
            Preview();
            Stage.After(0.8f, Cast);
        }

        private void Select(int shape)
        {
            selected = shape;
            ResetFloor();
        }

        private IReadOnlyList<Cell> PreviewCells()
        {
            if (Mode == DemoMode.With)
            {
                Flash(attack);
                Flash(shapes[selected]);
                return attack.Preview(shapes[selected]);
            }
            Flash(naive);
            return naive.Preview((NaiveShape)selected);
        }

        private void Preview()
        {
            ResetFloor();
            IReadOnlyList<Cell> cells = PreviewCells();
            foreach (Cell cell in cells) Stage.Tint(tiles[cell.X, cell.Y], previewColor);
            Stage.SetLabel(orb, cells.Count + " tiles previewed");
            Log(shapeNames[selected] + ": preview lights " + cells.Count + " tiles");
        }

        private void Cast()
        {
            ResetFloor();
            IReadOnlyList<Cell> previewed = PreviewCells();
            IReadOnlyList<Cell> hit = Mode == DemoMode.With ? attack.Hit(shapes[selected]) : naive.Hit((NaiveShape)selected);
            foreach (Cell cell in previewed) Stage.Tint(tiles[cell.X, cell.Y], previewColor);
            Stage.Punch(orb);

            int damaged = 0;
            foreach (Cell cell in hit)
            {
                Stage.Tint(tiles[cell.X, cell.Y], hitColor);
                Stage.Punch(tiles[cell.X, cell.Y]);
                List<Transform> enemy = enemies[cell.Y * AreaAttack.Size + cell.X];
                if (enemy == null) continue;
                damaged++;
                foreach (Transform part in enemy)
                {
                    Stage.Tint(part, hurtColor);
                    Stage.Punch(part);
                }
            }

            bool missed = hit.Count != previewed.Count;
            Stage.SetLabel(orb, previewed.Count + " previewed, " + hit.Count + " hit");
            Metric("previewed / hit", previewed.Count + " / " + hit.Count, missed);
            Log(shapeNames[selected] + ": hit " + hit.Count + " tiles, " + damaged + " enemies damaged",
                missed ? LogKind.Bad : LogKind.Good);
        }

        private void ResetFloor()
        {
            for (int y = 0; y < AreaAttack.Size; y++)
                for (int x = 0; x < AreaAttack.Size; x++)
                    Stage.Tint(tiles[x, y], TileColor(x, y));
            foreach (List<Transform> enemy in enemies)
                if (enemy != null)
                    foreach (Transform part in enemy) Stage.Tint(part, enemyColor);
            Stage.SetLabel(orb, "caster");
        }

        private static Color TileColor(int x, int y) => (x + y) % 2 == 0 ? tileColor : otherTileColor;

        private static Vector3 At(int x, int y, float height) =>
            new Vector3(x - AreaAttack.Size / 2, height, y - AreaAttack.Size / 2);
    }
}
