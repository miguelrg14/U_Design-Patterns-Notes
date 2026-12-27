using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D20_Iterator
{
    /// <summary>Two scouts walk one dungeon; the left half of a room shows A's visit, the right half B's.</summary>
    public sealed partial class IteratorDemo : DemoBase
    {
        private const int Rooms = 9, Entrance = 1;
        private const float Spacing = 3f, Half = 1.05f;

        private static readonly (int, int)[] corridors =
            { (1, 0), (1, 2), (1, 4), (0, 3), (3, 6), (4, 5), (4, 7), (5, 8) };
        private static readonly string[] scoutNames = { "A", "B" };
        private static readonly string[] orderNames = { "Nearest first", "Deepest first" };
        private static readonly Color[] scoutColors = { DemoUI.Hex(0xF2C14E), DemoUI.Hex(0x4FB3D9) };
        private static readonly Color floorColor = DemoUI.Hex(0x3A4258);
        private static readonly Color entranceColor = DemoUI.Hex(0x4C8C4A);
        private static readonly Color stoneColor = DemoUI.Hex(0x8C8473);
        private static readonly Color groundColor = DemoUI.Hex(0x1E2230);

        private readonly Transform[,] halves = new Transform[2, Rooms];
        private readonly Transform[] scouts = new Transform[2];
        private readonly Transform[] heads = new Transform[2];
        private readonly int[] seen = new int[2];
        private readonly int[] order = { 0, 1 };
        private readonly bool[] over = new bool[2];
        private readonly IEnumerator<Room>[] walks = new IEnumerator<Room>[2];
        private DungeonMap map;
        private NaiveDungeonMap naive;

        protected override void Build(DemoMode mode)
        {
            map = new DungeonMap(Rooms, Entrance, corridors);
            naive = mode == DemoMode.Without ? new NaiveDungeonMap(map) : null;

            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.5f, 0f), new Vector3(9.6f, 0.2f, 9.6f), groundColor);
            foreach ((int a, int b) in corridors)
                Stage.Line(Centre(a) + Vector3.down * 0.35f, Centre(b) + Vector3.down * 0.35f, stoneColor, 0.45f);
            for (int room = 0; room < Rooms; room++)
            {
                Vector3 at = Centre(room);
                for (int s = 0; s < 2; s++)
                    halves[s, room] = Stage.Add(PrimitiveType.Cube, at + new Vector3((s - 0.5f) * Half, -0.15f, 0f),
                        new Vector3(Half - 0.03f, 0.2f, 2f), room == Entrance ? entranceColor : floorColor);
                Stage.Add(PrimitiveType.Cube, at + new Vector3(0f, 0.15f, 1.05f), new Vector3(2.2f, 0.5f, 0.12f),
                    stoneColor, room == Entrance ? "entrance" : "room " + (room + 1));
            }
            for (int s = 0; s < 2; s++)
            {
                Vector3 at = Spot(s, Entrance);
                scouts[s] = Stage.Add(PrimitiveType.Capsule, at + Vector3.up * 0.35f, new Vector3(0.45f, 0.35f, 0.45f), scoutColors[s]);
                heads[s] = Stage.Add(PrimitiveType.Sphere, at + Vector3.up * 0.9f, Vector3.one * 0.42f, scoutColors[s], scoutNames[s]);
                Restart(s);
            }
            Stage.Frame(new Vector3(0f, 0f, 0.1f), 8.2f, 55f);
            ShowMetric();
        }

        protected override void DrawControls()
        {
            if (Mode == DemoMode.With)
            {
                Choice("Order of A", order[0], orderNames, index => ChangeOrder(0, index));
                Choice("Order of B", order[1], orderNames, index => ChangeOrder(1, index));
            }
            else GUILayout.Label("The cursor lives in the map: no order to choose.", DemoUI.Small);
            Button("Step A", () => Advance(0));
            Button("Step B", () => Advance(1));
            Button("Step both", Both);
        }

        protected override void Showcase()
        {
            for (int i = 0; i < Rooms; i++) Stage.After(i * 0.3f, Both);
        }

        private static Vector3 Centre(int room) => new Vector3((room % 3 - 1) * Spacing, 0f, (room / 3 - 1) * Spacing);

        private static Vector3 Spot(int scout, int room) => Centre(room) + new Vector3((scout - 0.5f) * Half, 0f, -0.2f);

        private void Both()
        {
            Advance(0);
            Advance(1);
        }

        private void ChangeOrder(int scout, int index)
        {
            order[scout] = index;
            Restart(scout);
            ShowMetric();
            Log(scoutNames[scout] + " starts again, " + orderNames[index].ToLowerInvariant());
        }

        private void Restart(int scout)
        {
            seen[scout] = 0;
            over[scout] = false;
            walks[scout] = (order[scout] == 0 ? map.NearestFirst() : map.DeepestFirst()).GetEnumerator();
            for (int room = 0; room < Rooms; room++)
                Stage.Tint(halves[scout, room], room == Entrance ? entranceColor : floorColor);
            MoveScout(scout, Entrance);
        }

        private void Advance(int scout)
        {
            Room room;
            if (Mode == DemoMode.With)
            {
                Flash(map);
                Flash(walks[scout]);
                room = walks[scout].MoveNext() ? walks[scout].Current : null;
            }
            else
            {
                Flash(naive);
                room = naive.Next();
            }

            if (room == null)
            {
                bool first = !over[scout];
                over[scout] = true;
                if (first)
                    Log(scoutNames[scout] + ": walk over, " + seen[scout] + " of " + Rooms + " rooms",
                        seen[scout] == Rooms ? LogKind.Good : LogKind.Bad);
            }
            else
            {
                Flash(room);
                seen[scout]++;
                Stage.Tint(halves[scout, room.Index], scoutColors[scout]);
                MoveScout(scout, room.Index);
                Log(scoutNames[scout] + " enters room " + (room.Index + 1));
            }
            ShowMetric();
        }

        private void MoveScout(int scout, int room)
        {
            Vector3 at = Spot(scout, room);
            Stage.Move(scouts[scout], at + Vector3.up * 0.35f, 0.2f);
            Stage.Move(heads[scout], at + Vector3.up * 0.9f, 0.2f);
        }

        private void ShowMetric()
        {
            bool shortChanged = over[0] && seen[0] < Rooms || over[1] && seen[1] < Rooms;
            Metric("rooms seen by A / B", seen[0] + " / " + seen[1], shortChanged);
        }
    }
}
