using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D07_AbstractFactory
{
    /// <summary>A room needs a wall, a door and a guardian of the same biome.</summary>
    public sealed partial class AbstractFactoryDemo : DemoBase
    {
        private const float ShrinkTime = 0.6f;
        private const float ShrunkScale = 0.45f;

        private static readonly Color groundColor = DemoUI.Hex(0x232938);
        private static readonly Color floorColor = DemoUI.Hex(0x3A4258);
        private static readonly Color failColor = DemoUI.Hex(0xE0533D);
        private static readonly Color[] mainColors = { DemoUI.Hex(0x7A2E22), DemoUI.Hex(0x6FA8D6) };
        private static readonly Color[] trimColors = { DemoUI.Hex(0xF08A2C), DemoUI.Hex(0xE4F4FF) };
        private static readonly string[] slotNames = { "wall", "door", "guardian" };
        private static readonly Vector3[] slots =
            { new Vector3(-3.2f, 0f, 0.9f), new Vector3(0f, 0f, 0.9f), new Vector3(3f, 0f, 0.3f) };

        private readonly List<Transform> parts = new List<Transform>();
        private readonly List<Transform> shrinking = new List<Transform>();
        private readonly List<Vector3> fullSizes = new List<Vector3>();
        private readonly Transform[] pads = new Transform[RoomRules.PieceCount];
        private readonly Transform[] kitBoxes = new Transform[2];
        private RoomAssembler assembler;
        private NaiveRoomAssembler naive;
        private IRoomKit kit;
        private Biome biome;
        private float shrinkTime;

        protected override void Build(DemoMode mode)
        {
            biome = Biome.Lava;
            parts.Clear();
            shrinking.Clear();
            fullSizes.Clear();

            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.35f, -0.3f), new Vector3(11f, 0.2f, 7.4f), groundColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.2f, 0.7f), new Vector3(10f, 0.2f, 4f), floorColor);
            for (int i = 0; i < RoomRules.PieceCount; i++)
                pads[i] = Stage.Add(PrimitiveType.Cube, slots[i] + new Vector3(0f, -0.05f, -1.1f),
                    new Vector3(2.4f, 0.1f, 0.4f), groundColor, (i + 1) + ". " + slotNames[i]);
            for (int i = 0; i < 2; i++)
                kitBoxes[i] = Stage.Add(PrimitiveType.Cube, new Vector3(i * 4f - 2f, 0f, -2.9f),
                    new Vector3(1.6f, 0.6f, 0.8f), mainColors[i], i == 0 ? "lava kit" : "ice kit");

            Stage.Frame(new Vector3(0f, 0.4f, -0.3f), 8f);
            StartRoom();
        }

        protected override void DrawControls()
        {
            Button("Place next piece", PlaceNext, Pieces.Count < RoomRules.PieceCount);
            Button("Change biome", ChangeBiome);
            Button("New room", StartRoom);
        }

        protected override void Tick(float dt)
        {
            if (shrinking.Count == 0 || shrinkTime >= ShrinkTime) return;
            shrinkTime += dt;
            float scale = Mathf.Lerp(1f, ShrunkScale, shrinkTime / ShrinkTime);
            for (int i = 0; i < shrinking.Count; i++) shrinking[i].localScale = fullSizes[i] * scale;
        }

        protected override void Showcase()
        {
            PlaceNext();
            Stage.After(0.5f, ChangeBiome);
            Stage.After(0.9f, PlaceNext);
            Stage.After(1.4f, PlaceNext);
        }

        private IReadOnlyList<IRoomPiece> Pieces => Mode == DemoMode.With ? assembler.Pieces : naive.Pieces;

        private void StartRoom()
        {
            foreach (Transform part in parts) Stage.Remove(part);
            parts.Clear();
            shrinking.Clear();
            fullSizes.Clear();

            if (Mode == DemoMode.With)
            {
                kit = biome == Biome.Lava ? new LavaKit() : (IRoomKit)new IceKit();
                assembler = new RoomAssembler(kit);
            }
            else naive = new NaiveRoomAssembler { CurrentBiome = biome };

            ShowBiome();
            ShowMetric();
            Log("New " + biome + " room");
        }

        private void ChangeBiome()
        {
            biome = biome == Biome.Lava ? Biome.Ice : Biome.Lava;
            if (Mode == DemoMode.Without)
            {
                naive.CurrentBiome = biome;
                Flash(naive);
                Log("CurrentBiome = " + biome + ", read by the next piece");
            }
            else Log(biome + " chosen: applies to the next room");
            ShowBiome();
        }

        private void PlaceNext()
        {
            IRoomPiece piece;
            if (Mode == DemoMode.With)
            {
                piece = assembler.PlaceNext();
                if (piece == null) return;
                Flash(assembler);
                Flash(kit);
            }
            else
            {
                piece = naive.PlaceNext();
                if (piece == null) return;
                Flash(naive);
            }

            int slot = Pieces.Count - 1;
            int first = parts.Count;
            if (piece is IWall) AddWall(slots[slot], (int)piece.Biome);
            else if (piece is IDoor) AddDoor(slots[slot], (int)piece.Biome);
            else AddGuardian(slots[slot], (int)piece.Biome);

            bool stranger = piece.Biome != Pieces[0].Biome;
            if (stranger)
            {
                // Finish the previous melt, or restarting the timer would grow it back
                for (int i = 0; i < shrinking.Count; i++) shrinking[i].localScale = fullSizes[i] * ShrunkScale;
                shrinking.Clear();
                fullSizes.Clear();
            }
            for (int i = first; i < parts.Count; i++)
            {
                if (stranger)
                {
                    Stage.Tint(parts[i], failColor);
                    shrinking.Add(parts[i]);
                    fullSizes.Add(parts[i].localScale);
                }
                else
                {
                    Vector3 home = parts[i].position;
                    parts[i].position = home + Vector3.up * 1.5f;
                    Stage.Move(parts[i], home, 0.3f);
                }
            }
            if (stranger)
            {
                shrinkTime = 0f;
                Stage.SetLabel(pads[slot], piece.GetType().Name + ": melts");
                Log(piece.GetType().Name + " does not fit a " + Pieces[0].Biome + " room", LogKind.Bad);
            }
            else
            {
                Stage.SetLabel(pads[slot], piece.GetType().Name);
                Log("Placed " + piece.GetType().Name, LogKind.Good);
            }
            ShowMetric();
        }

        private void ShowBiome()
        {
            for (int i = 0; i < 2; i++)
                kitBoxes[i].position = new Vector3(i * 4f - 2f, i == (int)biome ? 0.35f : 0f, -2.9f);
            if (Pieces.Count > 0) return;
            for (int i = 0; i < RoomRules.PieceCount; i++) Stage.SetLabel(pads[i], (i + 1) + ". " + slotNames[i]);
        }

        private void ShowMetric()
        {
            int strangers = RoomRules.OutOfFamily(Pieces);
            Metric("pieces out of family", strangers.ToString(), strangers > 0);
        }

        private void Part(PrimitiveType type, Vector3 position, Vector3 size, Color color)
        {
            parts.Add(Stage.Add(type, position, size, color));
        }

        private void AddWall(Vector3 at, int family)
        {
            for (int row = 0; row < 4; row++)
            for (int column = 0; column < 3; column++)
                Part(PrimitiveType.Cube, at + new Vector3((column - 1) * 0.8f + (row % 2) * 0.2f - 0.1f, 0.2f + row * 0.4f, 0f),
                    new Vector3(0.74f, 0.34f, 0.5f), (row + column) % 3 == 0 ? trimColors[family] : mainColors[family]);
        }

        private void AddDoor(Vector3 at, int family)
        {
            for (int side = -1; side <= 1; side += 2)
                Part(PrimitiveType.Cube, at + new Vector3(side * 0.9f, 0.9f, 0f), new Vector3(0.4f, 1.8f, 0.6f), mainColors[family]);
            Part(PrimitiveType.Cube, at + new Vector3(0f, 2f, 0f), new Vector3(2.3f, 0.4f, 0.7f), mainColors[family]);
            Part(PrimitiveType.Cube, at + new Vector3(0f, 0.8f, 0f), new Vector3(1.3f, 1.6f, 0.2f), trimColors[family]);
            Part(PrimitiveType.Sphere, at + new Vector3(0.4f, 0.8f, -0.2f), Vector3.one * 0.2f, mainColors[family]);
        }

        private void AddGuardian(Vector3 at, int family)
        {
            Part(PrimitiveType.Capsule, at + new Vector3(0f, 0.7f, 0f), new Vector3(0.9f, 0.7f, 0.9f), mainColors[family]);
            Part(PrimitiveType.Sphere, at + new Vector3(0f, 1.7f, 0f), Vector3.one * 0.7f, trimColors[family]);
            Part(PrimitiveType.Cylinder, at + new Vector3(0.75f, 1.1f, 0f), new Vector3(0.12f, 1.1f, 0.12f), floorColor);
            Part(PrimitiveType.Sphere, at + new Vector3(0.75f, 2.3f, 0f), new Vector3(0.25f, 0.45f, 0.25f), trimColors[family]);
        }
    }
}
