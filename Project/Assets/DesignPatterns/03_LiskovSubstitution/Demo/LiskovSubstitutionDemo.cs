using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D03_LiskovSubstitution
{
    /// <summary>A patrol order walks a unit to the end of a 20 m track.</summary>
    public sealed partial class LiskovSubstitutionDemo : DemoBase
    {
        private const float StartX = -4.4f, UnitsPerMetre = 0.44f, LaneSpacing = 2.6f, WalkSeconds = 1.4f;

        private static readonly string[] allNames = { "Scout", "Wagon", "Turret" };
        private static readonly string[] typedNames = { "Scout", "Wagon", "Turret (not movable)" };
        private static readonly Color grassColor = DemoUI.Hex(0x2F4A3A);
        private static readonly Color laneColor = DemoUI.Hex(0x6B5B45);
        private static readonly Color goalColor = DemoUI.Hex(0xE9E4D4);
        private static readonly Color stuckColor = DemoUI.Hex(0xE0533D);
        private static readonly Color[] unitColors = { DemoUI.Hex(0x5FB878), DemoUI.Hex(0xD09A55), DemoUI.Hex(0x8FA0B8) };

        private readonly List<Transform>[] bodies = { new List<Transform>(), new List<Transform>(), new List<Transform>() };
        private readonly List<Vector3>[] offsets = { new List<Vector3>(), new List<Vector3>(), new List<Vector3>() };
        private Patrol patrol;
        private NaivePatrol naivePatrol;
        private int selected;

        protected override void Build(DemoMode mode)
        {
            patrol = mode == DemoMode.With ? new Patrol() : null;
            naivePatrol = mode == DemoMode.Without ? new NaivePatrol() : null;

            float goalX = StartX + Unit.TrackEnd * UnitsPerMetre;
            Box(new Vector3(0f, -0.25f, 0f), new Vector3(12f, 0.2f, 9f), grassColor);
            for (int lane = 0; lane < 3; lane++)
                Box(new Vector3(0f, -0.1f, LaneZ(lane)), new Vector3(10.4f, 0.1f, 1.5f), laneColor);
            for (int metres = 0; metres <= 20; metres += 5)
            {
                Vector3 at = new Vector3(StartX + metres * UnitsPerMetre, -0.04f, 0f);
                Box(at, new Vector3(0.06f, 0.02f, 7f), metres == 20 ? goalColor : grassColor);
                Stage.Add(PrimitiveType.Cylinder, new Vector3(at.x, 0.2f, -4f), new Vector3(0.18f, 0.25f, 0.18f),
                    goalColor, metres + " m");
            }
            for (int side = -1; side <= 1; side += 2)
                Box(new Vector3(goalX, 0.7f, side * 3.7f), new Vector3(0.15f, 1.5f, 0.15f), goalColor);
            for (int i = 0; i < 9; i++)
                Stage.Add(PrimitiveType.Sphere, new Vector3(-5.6f + i * 1.4f, 0.1f, 4.1f + i % 2 * 0.3f),
                    Vector3.one * (0.6f + i % 3 * 0.15f), grassColor * 1.5f);

            for (int i = 0; i < 3; i++) BuildUnit(i);
            Stage.Frame(new Vector3(0f, 0f, 0f), 8.7f, 50f);
            Metric("steps / reached", "0 / -");
        }

        protected override void DrawControls()
        {
            Choice("Unit", selected, Mode == DemoMode.With ? typedNames : allNames, unit => selected = unit);
            // With the principle a turret is not an IMovable, so there is nothing to order
            Button("Order patrol", () => Order(selected), Mode == DemoMode.Without || selected != 2);
        }

        protected override void Showcase()
        {
            for (int i = 0; i < 3; i++) Order(i);
        }

        private void Order(int lane)
        {
            float metres;
            int steps;
            if (Mode == DemoMode.With)
            {
                Unit unit = lane == 0 ? new Scout() : lane == 1 ? (Unit)new Wagon() : new Turret();
                if (!(unit is IMovable movable))
                {
                    Log("Turret is not IMovable: the order does not compile", LogKind.Good);
                    return;
                }
                Flash(patrol);
                Flash(unit);
                steps = patrol.StepsToReach(movable, Unit.TrackEnd);
                metres = movable.Position;
            }
            else
            {
                NaiveWalker walker = lane == 0 ? new NaiveScout() : lane == 1 ? (NaiveWalker)new NaiveWagon() : new NaiveTurret();
                Flash(naivePatrol);
                Flash(walker);
                steps = naivePatrol.StepsToReach(walker, Unit.TrackEnd);
                metres = walker.Position;
            }

            bool reached = metres >= Unit.TrackEnd;
            Walk(lane, metres);
            Stage.SetLabel(bodies[lane][1], allNames[lane] + ": " + steps + " steps, " + metres + " m");
            Metric("steps / reached", steps + (reached ? " / yes" : " / no"), !reached);
            Log(allNames[lane] + ": " + steps + " steps, " + (reached ? "arrived" : "still at " + metres + " m"),
                reached ? LogKind.Good : LogKind.Bad);
        }

        private void Walk(int lane, float metres)
        {
            for (int i = 0; i < bodies[lane].Count; i++)
            {
                Transform part = bodies[lane][i];
                Vector3 home = new Vector3(StartX, 0f, LaneZ(lane)) + offsets[lane][i];
                part.position = home;
                Stage.Move(part, home + Vector3.right * (metres * UnitsPerMetre), WalkSeconds);
                Stage.Tint(part, unitColors[lane]);
                if (metres >= Unit.TrackEnd) continue;

                // Stuck: it strains for a while and then turns red
                for (int k = 0; k < 3; k++) Stage.After(k * 0.3f, () => Stage.Punch(part));
                Stage.After(0.9f, () => Stage.Tint(part, stuckColor));
            }
        }

        private void BuildUnit(int lane)
        {
            bodies[lane].Clear();
            offsets[lane].Clear();
            if (lane == 0)
            {
                Part(0, PrimitiveType.Capsule, new Vector3(0f, 0.55f, 0f), new Vector3(0.65f, 0.55f, 0.65f));
                Part(0, PrimitiveType.Sphere, new Vector3(0f, 1.35f, 0f), Vector3.one * 0.5f);
            }
            else if (lane == 1)
            {
                Part(1, PrimitiveType.Cube, new Vector3(0f, 0.6f, 0f), new Vector3(1.2f, 0.5f, 0.8f));
                Part(1, PrimitiveType.Cube, new Vector3(-0.15f, 1.05f, 0f), new Vector3(0.75f, 0.4f, 0.7f));
                for (int i = 0; i < 4; i++)
                    Part(1, PrimitiveType.Sphere, new Vector3(i % 2 * 0.8f - 0.4f, 0.22f, i / 2 * 0.9f - 0.45f),
                        new Vector3(0.45f, 0.45f, 0.16f));
            }
            else
            {
                Part(2, PrimitiveType.Cylinder, new Vector3(0f, 0.35f, 0f), new Vector3(0.95f, 0.35f, 0.95f));
                Part(2, PrimitiveType.Sphere, new Vector3(0f, 0.85f, 0f), Vector3.one * 0.7f);
                Part(2, PrimitiveType.Cube, new Vector3(0.55f, 0.95f, 0f), new Vector3(0.8f, 0.18f, 0.18f));
            }
            bool fixedUnit = Mode == DemoMode.With && lane == 2;
            Stage.SetLabel(bodies[lane][1], allNames[lane] + (fixedUnit ? " (not movable)" : ""));
        }

        private void Part(int lane, PrimitiveType type, Vector3 offset, Vector3 size)
        {
            offsets[lane].Add(offset);
            bodies[lane].Add(Stage.Add(type, new Vector3(StartX, 0f, LaneZ(lane)) + offset, size, unitColors[lane]));
        }

        private Transform Box(Vector3 position, Vector3 size, Color color) =>
            Stage.Add(PrimitiveType.Cube, position, size, color);

        private static float LaneZ(int lane) => (1 - lane) * LaneSpacing;
    }
}
