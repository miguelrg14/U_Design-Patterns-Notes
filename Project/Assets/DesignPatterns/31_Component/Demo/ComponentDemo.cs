using UnityEngine;

namespace DesignPatterns.D31_Component
{
    /// <summary>A rescue robot on a course: one class per robot, or one robot with parts.</summary>
    public sealed partial class ComponentDemo : DemoBase
    {
        private const float StartX = -6.1f, GoalX = 5.5f, Speed = 4.3f;
        private const float RideHeight = 0.55f;

        private static readonly string[] classNames = { "Boat", "Drone", "Miner" };
        private static readonly string[] partNames = { "Hull", "Rotor", "Lamp" };
        private static readonly string[] failures = { "sank", "fell", "too dark" };
        private static readonly float[] zoneStart = { -4.6f, -1.2f, 2.2f };
        private static readonly float[] zoneEnd = { -2.2f, 1.2f, 4.8f };

        private static readonly Color earthColor = DemoUI.Hex(0x4A3F35);
        private static readonly Color grassColor = DemoUI.Hex(0x46603F);
        private static readonly Color leafColor = DemoUI.Hex(0x33503A);
        private static readonly Color waterColor = DemoUI.Hex(0x2F6E9E);
        private static readonly Color deepColor = DemoUI.Hex(0x101119);
        private static readonly Color rockColor = DemoUI.Hex(0x2C2A38);
        private static readonly Color bodyColor = DemoUI.Hex(0xD9DCE6);
        private static readonly Color dimColor = DemoUI.Hex(0x555866);
        private static readonly Color eyeColor = DemoUI.Hex(0x6ECDA5);
        private static readonly Color hullColor = DemoUI.Hex(0xE08A3C);
        private static readonly Color rotorColor = DemoUI.Hex(0x7FC4E8);
        private static readonly Color glowColor = DemoUI.Hex(0xFFE27A);
        private static readonly Color catColor = DemoUI.Hex(0xE8A95B);

        private readonly IRobotPart[] parts = { new Hull(), new Rotor(), new Lamp() };
        private readonly bool[] worn = new bool[3];
        private Robot robot;
        private NaiveRobot naive;
        private CourseRun run;
        private Transform body, head, cat, blades;
        private Transform[] pieces;
        private Vector3[] offsets;
        private int[] piecePart;
        private int choice = 1;
        private float x, y, spin;
        private bool moving, failed;

        protected override void Build(DemoMode mode)
        {
            bool with = mode == DemoMode.With;
            robot = with ? new Robot() : null;
            choice = 1;
            naive = with ? null : NewNaive(choice);
            for (int i = 0; i < 3; i++) worn[i] = false;
            spin = 0f;

            BuildCourse();
            BuildRobot();
            if (with) SetPart(0, true);
            BuildShelf();
            ResetRun();
            Stage.Frame(new Vector3(0f, 0.3f, -0.5f), 11.2f, 40f);
            Metric("robots / classes", with ? (1 << parts.Length) + " / " + parts.Length
                : classNames.Length + " / " + classNames.Length, !with);
        }

        protected override void Tick(float dt)
        {
            spin += dt * 900f;
            if (moving) Advance(dt);
            else if (failed) Settle(dt);
            Place();
        }

        protected override void DrawControls()
        {
            if (Mode == DemoMode.Without) Choice("Class", choice, classNames, Pick);
            else
                for (int i = 0; i < parts.Length; i++)
                {
                    int index = i;
                    Toggle(partNames[i], worn[i], value => SetPart(index, value));
                }
            Button("Go", Go);
        }

        protected override void Showcase()
        {
            if (Mode == DemoMode.Without) Pick(1);
            else
                for (int i = 0; i < parts.Length; i++) SetPart(i, true);
            Go();
        }

        private static NaiveRobot NewNaive(int index) =>
            index == 0 ? new NaiveBoatRobot() : index == 1 ? (NaiveRobot)new NaiveDroneRobot() : new NaiveMinerRobot();

        private bool Handles(Zone zone) => Mode == DemoMode.With ? robot.Handles(zone) : naive.Handles(zone);

        private void Pick(int index)
        {
            choice = index;
            naive = NewNaive(index);
            Flash(naive);
            ResetRun();
        }

        private void SetPart(int index, bool value)
        {
            worn[index] = value;
            if (value)
            {
                robot.Add(parts[index]);
                Flash(parts[index]);
            }
            else robot.Remove(parts[index]);
        }

        private void Go()
        {
            ResetRun();
            moving = true;
            Log(Mode == DemoMode.With ? "The robot sets off" : classNames[choice] + " robot sets off");
        }

        private void ResetRun()
        {
            run = new CourseRun();
            x = StartX;
            y = RideHeight;
            moving = false;
            failed = false;
            Stage.SetLabel(head, "");
            Metric("zones crossed", "0 / " + CourseRun.Zones.Count);
        }

        private void Advance(float dt)
        {
            x += Speed * dt;
            int zone = run.Crossed;
            float height = RideHeight;
            if (!run.Finished && x > zoneStart[zone])
            {
                if (!Handles(run.Next))
                {
                    Fail(zone);
                    return;
                }
                float along = Mathf.InverseLerp(zoneStart[zone], zoneEnd[zone], x);
                if (run.Next == Zone.Pond) height = 0.35f + 0.06f * Mathf.Sin(x * 9f);
                if (run.Next == Zone.Chasm) height = RideHeight + Mathf.Sin(Mathf.PI * along);
                if (x >= zoneEnd[zone]) Cross();
            }
            y = height;
            if (x < GoalX) return;

            x = GoalX;
            moving = false;
            Stage.Punch(cat);
            Stage.SetLabel(head, "arrived");
            Log("The cat is safe", LogKind.Good);
        }

        private void Cross()
        {
            Flash(run);
            if (Mode == DemoMode.With)
            {
                Flash(robot);
                Flash(nameof(IRobotPart));
                Flash(robot.PartFor(run.Next));
            }
            else Flash(naive);
            run.Step(Handles);
            Metric("zones crossed", run.Crossed + " / " + CourseRun.Zones.Count);
        }

        private void Fail(int zone)
        {
            moving = false;
            failed = true;
            x = zoneStart[zone] + 0.8f;
            Flash(run);
            Flash((object)robot ?? naive);
            Stage.SetLabel(head, failures[zone]);
            Metric("zones crossed", run.Crossed + " / " + CourseRun.Zones.Count, true);
            Log("Robot " + failures[zone] + " at the " + run.Next.ToString().ToLowerInvariant(), LogKind.Bad);
        }

        private void Settle(float dt)
        {
            float rest = run.Next == Zone.Pond ? -0.25f : run.Next == Zone.Chasm ? -1.1f : RideHeight;
            y = Mathf.MoveTowards(y, rest, dt * 3f);
        }

        // Pieces follow the robot; those of a part show only while it is worn
        private void Place()
        {
            bool dark = failed && run.Next == Zone.Tunnel;
            Stage.Tint(body, dark ? dimColor : bodyColor);
            Stage.Tint(head, dark ? dimColor : bodyColor);
            var position = new Vector3(x, y, 0f);
            for (int i = 0; i < pieces.Length; i++)
            {
                int part = piecePart[i];
                bool visible = part < 0 || (Mode == DemoMode.With ? worn[part] : naive.Handles(CourseRun.Zones[part]));
                pieces[i].gameObject.SetActive(visible);
                pieces[i].position = position + offsets[i];
            }
            blades.rotation = Quaternion.Euler(0f, spin, 0f);
        }

        private void BuildRobot()
        {
            pieces = new Transform[11];
            offsets = new Vector3[11];
            piecePart = new int[11];
            int n = 0;
            Transform Piece(int part, PrimitiveType type, Vector3 offset, Vector3 size, Color color)
            {
                pieces[n] = Stage.Add(type, offset, size, color);
                offsets[n] = offset;
                piecePart[n] = part;
                return pieces[n++];
            }

            body = Piece(-1, PrimitiveType.Cube, Vector3.zero, new Vector3(0.7f, 0.55f, 0.6f), bodyColor);
            head = Piece(-1, PrimitiveType.Sphere, new Vector3(0f, 0.5f, 0f), Vector3.one * 0.45f, bodyColor);
            Piece(-1, PrimitiveType.Sphere, new Vector3(0.18f, 0.55f, -0.16f), Vector3.one * 0.14f, eyeColor);
            for (int side = -1; side <= 1; side += 2)
                Piece(-1, PrimitiveType.Sphere, new Vector3(side * 0.25f, -0.32f, -0.25f), Vector3.one * 0.25f, deepColor);
            Piece(0, PrimitiveType.Capsule, new Vector3(0f, -0.2f, -0.42f), new Vector3(0.35f, 0.65f, 0.35f), hullColor)
                .rotation = Quaternion.Euler(0f, 0f, 90f);
            Piece(1, PrimitiveType.Cylinder, new Vector3(0f, 0.82f, 0f), new Vector3(0.08f, 0.14f, 0.08f), rotorColor);
            blades = Piece(1, PrimitiveType.Cube, new Vector3(0f, 0.98f, 0f), new Vector3(1.4f, 0.05f, 0.16f), rotorColor);
            Piece(2, PrimitiveType.Cube, new Vector3(0.42f, 0.12f, -0.1f), Vector3.one * 0.2f, dimColor);
            Piece(2, PrimitiveType.Sphere, new Vector3(0.6f, 0.12f, -0.1f), Vector3.one * 0.28f, glowColor);
            Piece(2, PrimitiveType.Cylinder, new Vector3(1.05f, -0.4f, 0f), new Vector3(1f, 0.01f, 1f), glowColor);
        }

        private void Slab(float from, float to, Color top)
        {
            float middle = (from + to) * 0.5f;
            Stage.Add(PrimitiveType.Cube, new Vector3(middle, -0.7f, 0f), new Vector3(to - from, 1.2f, 3f), earthColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(middle, -0.05f, 0f), new Vector3(to - from, 0.1f, 3f), top);
        }

        private void BuildCourse()
        {
            Slab(-7f, -4.6f, grassColor);
            Slab(-2.2f, -1.2f, grassColor);
            Slab(1.2f, 2.2f, grassColor);
            Slab(2.2f, 4.8f, deepColor);
            Slab(4.8f, 7f, grassColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(-3.4f, -0.85f, 0f), new Vector3(2.4f, 0.9f, 3f), waterColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -1.7f, 0f), new Vector3(2.4f, 0.2f, 3f), deepColor);

            // No roof, so that the robot stays in sight
            Stage.Add(PrimitiveType.Cube, new Vector3(3.5f, 0.8f, 1.3f), new Vector3(2.6f, 1.6f, 0.4f), rockColor, "tunnel");
            for (int side = -1; side <= 1; side += 2)
                Stage.Add(PrimitiveType.Cube, new Vector3(3.5f + side * 1.25f, 0.6f, 0.9f), new Vector3(0.2f, 1.2f, 0.5f), rockColor);

            Stage.Add(PrimitiveType.Cube, new Vector3(-3.4f, 0.1f, 1.9f), new Vector3(0.12f, 0.6f, 0.12f), waterColor, "pond");
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, 0.1f, 1.9f), new Vector3(0.12f, 0.6f, 0.12f), rockColor, "chasm");

            foreach (float treeX in new[] { -6.4f, -5.2f, -1.7f, 1.7f, 5.2f })
            {
                Stage.Add(PrimitiveType.Cylinder, new Vector3(treeX, 0.3f, 1.2f), new Vector3(0.15f, 0.3f, 0.15f), earthColor);
                Stage.Add(PrimitiveType.Sphere, new Vector3(treeX, 0.85f, 1.2f), new Vector3(0.7f, 0.8f, 0.7f), leafColor);
            }

            // The cat on its lamp post
            Stage.Add(PrimitiveType.Cylinder, new Vector3(6.4f, 0.9f, 0f), new Vector3(0.14f, 0.9f, 0.14f), dimColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(6.4f, 1.85f, 0f), new Vector3(0.7f, 0.1f, 0.5f), dimColor);
            cat = Stage.Add(PrimitiveType.Sphere, new Vector3(6.4f, 2.15f, 0f), new Vector3(0.6f, 0.45f, 0.45f), catColor, "cat");
            Stage.Add(PrimitiveType.Sphere, new Vector3(6.15f, 2.45f, -0.05f), Vector3.one * 0.32f, catColor);
            for (int side = -1; side <= 1; side += 2)
                Stage.Add(PrimitiveType.Cube, new Vector3(6.15f + side * 0.1f, 2.65f, -0.05f), Vector3.one * 0.1f, catColor)
                    .rotation = Quaternion.Euler(0f, 0f, 45f);
        }

        // Workshop in front: the three classes, or the three parts
        private void BuildShelf()
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -1.3f, -3.4f), new Vector3(9f, 0.2f, 1.6f), rockColor);
            Color[] colors = { hullColor, rotorColor, glowColor };
            string[] labels = Mode == DemoMode.With
                ? new[] { "Hull", "Rotor", "Lamp" }
                : new[] { "Boat class", "Drone class", "Miner class" };
            PrimitiveType[] shapes = { PrimitiveType.Capsule, PrimitiveType.Cube, PrimitiveType.Sphere };
            Vector3[] sizes = { new Vector3(0.4f, 0.6f, 0.4f), new Vector3(1.3f, 0.12f, 0.25f), Vector3.one * 0.55f };
            for (int i = 0; i < 3; i++)
            {
                Transform item = Stage.Add(shapes[i], new Vector3((i - 1) * 3f, -0.85f, -3.4f), sizes[i], colors[i], labels[i]);
                if (i == 0) item.rotation = Quaternion.Euler(0f, 0f, 90f);
            }
        }
    }
}
