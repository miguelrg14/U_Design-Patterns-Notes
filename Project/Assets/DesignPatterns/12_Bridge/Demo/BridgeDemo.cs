using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D12_Bridge
{
    /// <summary>Spell shapes crossed with elements, on a floor of cells and a 3x3 table.</summary>
    public sealed partial class BridgeDemo : DemoBase
    {
        private const int Size = 7;
        private const float CellSize = 0.8f;

        private static readonly Cell target = new Cell(3, 4);
        private static readonly string[] shapeNames = { "Bolt", "Nova", "Wall" };
        private static readonly string[] elementNames = { "Fire", "Ice", "Storm" };
        private static readonly Color[] elementColors = { DemoUI.Hex(0xE8663D), DemoUI.Hex(0x7FD0F0), DemoUI.Hex(0xE9D35B) };
        private static readonly Color floorDark = DemoUI.Hex(0x2E3547);
        private static readonly Color floorLight = DemoUI.Hex(0x3A4257);
        private static readonly Color missingColor = DemoUI.Hex(0x4A252B);
        private static readonly Color crossColor = DemoUI.Hex(0xE0533D);

        private readonly Transform[,] floor = new Transform[Size, Size];
        private readonly Transform[,] table = new Transform[3, 3];
        private readonly List<Transform> effects = new List<Transform>();
        private int shape, element, casts;

        protected override void Build(DemoMode mode)
        {
            effects.Clear();
            casts++;
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.35f, 1.4f), new Vector3(7.4f, 0.3f, 11f), DemoUI.Hex(0x1C2130));
            for (int x = 0; x < Size; x++)
                for (int z = 0; z < Size; z++)
                    floor[x, z] = Stage.Add(PrimitiveType.Cube, Ground(new Cell(x, z)) + Vector3.down * 0.1f,
                        new Vector3(0.74f, 0.2f, 0.74f), FloorColor(x, z));

            // The caster, at the near edge
            Vector3 caster = Ground(new Cell(3, -1));
            Stage.Add(PrimitiveType.Capsule, caster + Vector3.up * 0.45f, new Vector3(0.55f, 0.45f, 0.55f), DemoUI.Hex(0x6A5ACD));
            Stage.Add(PrimitiveType.Sphere, caster + Vector3.up * 1f, new Vector3(0.38f, 0.38f, 0.38f), DemoUI.Hex(0xF0C9A0), "caster");

            for (int s = 0; s < 3; s++)
            {
                Stage.Add(PrimitiveType.Cube, new Vector3(-2.3f, 0f, TableZ(s)), new Vector3(1.1f, 0.15f, 0.5f), DemoUI.Hex(0x56648A), shapeNames[s]);
                for (int e = 0; e < 3; e++) table[s, e] = AddTableCell(s, e, mode == DemoMode.With || Written(s, e));
            }
            for (int e = 0; e < 3; e++)
                Stage.Add(PrimitiveType.Cube, new Vector3(TableX(e), 0f, 6.4f), new Vector3(0.9f, 0.15f, 0.4f), elementColors[e], elementNames[e]);

            Stage.Frame(new Vector3(0f, 0f, 1.95f), 7.8f, 45f);
            bool with = mode == DemoMode.With;
            Metric("classes for full coverage", with ? "6" : "9", !with);
            Metric("a 4th element costs", with ? "1 class" : "3 classes", !with);
            Metric("combinations ready", with ? "9 / 9" : "4 / 9", !with);
        }

        protected override void DrawControls()
        {
            Choice("Shape", shape, shapeNames, value => shape = value);
            Choice("Element", element, elementNames, value => element = value);
            Button("Cast", Cast);
        }

        protected override void Showcase()
        {
            shape = 1;
            element = 0;
            Cast();
            // Ice nova: composed with the bridge, never written without it
            Stage.After(1.2f, () =>
            {
                element = 1;
                Cast();
            });
        }

        private void Cast()
        {
            ClearFloor();
            Stage.Punch(table[shape, element]);
            string combination = elementNames[element] + " " + shapeNames[shape];

            CastResult result = Mode == DemoMode.With ? CastBridged() : CastNaive();
            if (result == null)
            {
                Log("Naive" + elementNames[element] + shapeNames[shape] + " does not exist", LogKind.Bad);
                return;
            }

            int cast = casts;
            Transform orb = Stage.Add(PrimitiveType.Sphere, Ground(new Cell(3, -1)) + Vector3.up * 1.4f,
                new Vector3(0.4f, 0.4f, 0.4f), elementColors[element]);
            Stage.Move(orb, Ground(target) + Vector3.up * 0.4f, 0.35f, () =>
            {
                Stage.Remove(orb);
                if (cast == casts) Paint(result);
            });
            Log(combination + ": " + result.Cells.Count + " cells", Mode == DemoMode.With ? LogKind.Good : LogKind.Info);
        }

        private CastResult CastBridged()
        {
            IElement effect = element == 0 ? new Fire() : element == 1 ? new Ice() : (IElement)new Storm();
            Spell spell = shape == 0 ? new Bolt(effect) : shape == 1 ? new Nova(effect) : (Spell)new WallSpell(effect);
            Flash(spell);
            Flash(effect);
            return spell.Cast(target);
        }

        private CastResult CastNaive()
        {
            if (!Written(shape, element)) return null;
            if (shape == 1)
            {
                Flash(nameof(NaiveFireNova));
                return new NaiveFireNova().Cast(target);
            }
            if (element == 0)
            {
                Flash(nameof(NaiveFireBolt));
                return new NaiveFireBolt().Cast(target);
            }
            if (element == 1)
            {
                Flash(nameof(NaiveIceBolt));
                return new NaiveIceBolt().Cast(target);
            }
            Flash(nameof(NaiveStormBolt));
            return new NaiveStormBolt().Cast(target);
        }

        private static bool Written(int shapeIndex, int elementIndex) => shapeIndex == 0 || shapeIndex == 1 && elementIndex == 0;

        private void Paint(CastResult result)
        {
            foreach (CellEffect cell in result.Cells)
            {
                int e = (int)cell.Effect;
                Stage.Tint(floor[cell.Cell.X, cell.Cell.Z], Color.Lerp(elementColors[e], floorDark, 0.35f));

                // Flame, ice block or lightning rod
                PrimitiveType type = cell.Effect == Effect.Burn ? PrimitiveType.Sphere
                    : cell.Effect == Effect.Freeze ? PrimitiveType.Cube
                    : PrimitiveType.Cylinder;
                Vector3 size = cell.Effect == Effect.Burn ? new Vector3(0.35f, 0.6f, 0.35f)
                    : cell.Effect == Effect.Freeze ? new Vector3(0.45f, 0.45f, 0.45f)
                    : new Vector3(0.12f, 0.45f, 0.12f);
                float height = cell.Effect == Effect.Shock ? size.y : size.y * 0.5f;
                Vector3 ground = Ground(cell.Cell);
                Transform item = Stage.Add(type, ground, size, elementColors[e]);
                Stage.Move(item, ground + Vector3.up * height, 0.25f);
                effects.Add(item);
            }
        }

        private void ClearFloor()
        {
            casts++;
            foreach (Transform item in effects) Stage.Remove(item);
            effects.Clear();
            for (int x = 0; x < Size; x++)
                for (int z = 0; z < Size; z++) Stage.Tint(floor[x, z], FloorColor(x, z));
        }

        private Transform AddTableCell(int s, int e, bool exists)
        {
            var position = new Vector3(TableX(e), 0f, TableZ(s));
            Transform cell = Stage.Add(PrimitiveType.Cube, position, new Vector3(0.9f, exists ? 0.3f : 0.1f, 0.8f),
                exists ? elementColors[e] : missingColor);
            if (exists) return cell;
            Vector3 up = Vector3.up * 0.1f;
            Stage.Line(position + up + new Vector3(-0.3f, 0f, -0.25f), position + up + new Vector3(0.3f, 0f, 0.25f), crossColor, 0.08f);
            Stage.Line(position + up + new Vector3(-0.3f, 0f, 0.25f), position + up + new Vector3(0.3f, 0f, -0.25f), crossColor, 0.08f);
            return cell;
        }

        private static float TableX(int e) => -0.8f + e * 1.2f;

        private static float TableZ(int s) => 5.4f - s * 0.95f;

        private static Color FloorColor(int x, int z) => (x + z) % 2 == 0 ? floorDark : floorLight;

        private static Vector3 Ground(Cell cell) => new Vector3((cell.X - 3) * CellSize, 0f, (cell.Z - 3) * CellSize);
    }
}
