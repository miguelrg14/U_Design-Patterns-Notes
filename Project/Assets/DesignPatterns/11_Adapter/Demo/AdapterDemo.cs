using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D11_Adapter
{
    /// <summary>One kart, a gamepad and an old wheel with its own units.</summary>
    public sealed partial class AdapterDemo : DemoBase
    {
        private const float RunTime = 1.5f;
        private const float StartZ = -3.2f;
        private const float RoadHalfWidth = 1.3f;
        private const float TrailStep = 0.5f;

        private static readonly string[] deviceNames = { "Gamepad", "Retro wheel" };
        private static readonly Color grassColor = DemoUI.Hex(0x2E4A38);
        private static readonly Color roadColor = DemoUI.Hex(0x3A4258);
        private static readonly Color lineColor = DemoUI.Hex(0xE6E9F0);
        private static readonly Color kartColor = DemoUI.Hex(0xE0533D);
        private static readonly Color tyreColor = DemoUI.Hex(0x10131A);
        private static readonly Color driverColor = DemoUI.Hex(0xF0C9A0);
        private static readonly Color dialColor = DemoUI.Hex(0x1A1F2B);
        private static readonly Color needleColor = DemoUI.Hex(0x6ECDA5);
        private static readonly Vector3 dialCentre = new Vector3(-3.6f, 0.1f, 0f);
        private static readonly Vector3 pedalBase = new Vector3(3.4f, 0f, 0f);

        private readonly List<Transform> kartParts = new List<Transform>();
        private readonly List<Vector3> kartOffsets = new List<Vector3>();
        private readonly List<Transform> trail = new List<Transform>();
        private Kart kart;
        private NaiveKart naive;
        private PadInput pad;
        private RetroWheel wheel;
        private WheelAdapter adapter;
        private Transform dial, needle, pedalBar;
        private int device = 1;
        private float timeLeft;

        protected override void Build(DemoMode mode)
        {
            pad = new PadInput { Trigger = 0.8f };
            wheel = new RetroWheel { Angle = 450, Pedal = 55 };
            adapter = mode == DemoMode.With ? new WheelAdapter(wheel) : null;
            kartParts.Clear();
            kartOffsets.Clear();
            trail.Clear();
            timeLeft = 0f;

            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.35f, 0.3f), new Vector3(11f, 0.2f, 9.4f), grassColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.2f, 0.3f), new Vector3(RoadHalfWidth * 2f, 0.2f, 9.4f), roadColor);
            for (int side = -1; side <= 1; side += 2)
                Stage.Add(PrimitiveType.Cube, new Vector3(side * RoadHalfWidth, -0.08f, 0.3f), new Vector3(0.1f, 0.05f, 9.4f), lineColor);
            for (float z = -4f; z < 5f; z += 1.5f)
                Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.09f, z), new Vector3(0.12f, 0.03f, 0.7f), lineColor);

            dial = Stage.Add(PrimitiveType.Cylinder, dialCentre + Vector3.down * 0.15f, new Vector3(2.4f, 0.1f, 2.4f), dialColor);
            needle = Stage.Line(dialCentre, dialCentre + Vector3.forward, needleColor, 0.14f);
            Stage.Add(PrimitiveType.Sphere, dialCentre, Vector3.one * 0.3f, lineColor);
            Stage.Add(PrimitiveType.Cube, pedalBase + new Vector3(0f, -0.15f, 0f), new Vector3(1.4f, 0.2f, 1.4f), dialColor);
            pedalBar = Stage.Add(PrimitiveType.Cube, pedalBase, Vector3.one, needleColor);

            AddKartPart(PrimitiveType.Cube, new Vector3(0f, 0.3f, 0f), new Vector3(0.7f, 0.3f, 1.2f), kartColor);
            AddKartPart(PrimitiveType.Cube, new Vector3(0f, 0.25f, 0.7f), new Vector3(0.9f, 0.15f, 0.25f), lineColor);
            AddKartPart(PrimitiveType.Sphere, new Vector3(0f, 0.75f, -0.15f), Vector3.one * 0.45f, driverColor);
            for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                AddKartPart(PrimitiveType.Sphere, new Vector3(x * 0.48f, 0.2f, z * 0.4f), new Vector3(0.25f, 0.45f, 0.45f), tyreColor);

            Stage.Frame(new Vector3(0f, 0f, 0.3f), 8f);
            NewKart();
            ShowDevices();
        }

        protected override void DrawControls()
        {
            Choice("Device", device, deviceNames, SelectDevice);
            if (device == 1)
            {
                Slider("Raw angle", wheel.Angle, 0f, 900f, value =>
                {
                    wheel.Angle = Mathf.RoundToInt(value);
                    ShowDevices();
                });
                Slider("Raw pedal (255 = released)", wheel.Pedal, 0f, 255f, value =>
                {
                    wheel.Pedal = Mathf.RoundToInt(value);
                    ShowDevices();
                });
            }
            Button("Drive", Drive);
        }

        protected override void Tick(float dt)
        {
            if (timeLeft <= 0f) return;
            float step = Mathf.Min(dt, timeLeft);
            timeLeft -= step;

            Steering steering;
            float offset, distance;
            if (Mode == DemoMode.With)
            {
                steering = kart.Drive(Input, step);
                offset = kart.Offset;
                distance = kart.Distance;
            }
            else
            {
                steering = naive.Drive(Device, step);
                offset = naive.Offset;
                distance = naive.Distance;
            }
            PlaceKart(offset, distance);
            if (distance >= (trail.Count + 1) * TrailStep)
                trail.Add(Stage.Add(PrimitiveType.Sphere, new Vector3(offset, -0.05f, StartZ + distance), Vector3.one * 0.18f, kartColor));
            if (timeLeft <= 0f) Finish(steering, offset);
        }

        protected override void Showcase()
        {
            SelectDevice(1);
            Drive();
        }

        private ISteeringInput Input => device == 0 ? pad : (ISteeringInput)adapter;

        private object Device => device == 0 ? (object)pad : wheel;

        private void SelectDevice(int index)
        {
            device = index;
            timeLeft = 0f;
            NewKart();
            ShowDevices();
        }

        private void NewKart()
        {
            kart = Mode == DemoMode.With ? new Kart() : null;
            naive = Mode == DemoMode.Without ? new NaiveKart() : null;
            foreach (Transform dot in trail) Stage.Remove(dot);
            trail.Clear();
            PlaceKart(0f, 0f);
        }

        private void Drive()
        {
            NewKart();
            timeLeft = RunTime;
            if (Mode == DemoMode.With)
            {
                Flash(kart);
                Flash(Input);
                if (device == 1) Flash(wheel);
            }
            else
            {
                Flash(naive);
                Flash(Device);
            }
        }

        private void Finish(Steering steering, float offset)
        {
            float off = Mathf.Abs(offset);
            bool onRoad = off <= RoadHalfWidth;
            Stage.SetLabel(kartParts[2], off.ToString("0.0") + " m off centre");
            Metric("metres off centre", off.ToString("0.0"), off > 0.05f && Straight);
            Log("turn " + steering.Turn.ToString("0.00") + ", throttle " + steering.Throttle.ToString("0.00"));
            if (!onRoad) Log("The kart left the road", LogKind.Bad);
            else if (off < 0.05f) Log("Straight down the middle", LogKind.Good);
            else Log("Still on the road", LogKind.Info);
        }

        // Drifting is only a defect when the driver is holding the controls straight
        private bool Straight => device == 0 || wheel.Angle == 450;

        private void ShowDevices()
        {
            float radians = (wheel.Angle - 450) * 0.3f * Mathf.Deg2Rad;
            Stage.Stretch(needle, dialCentre, dialCentre + new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians)) * 1.1f, 0.14f);
            Stage.SetLabel(dial, "raw angle " + wheel.Angle);

            float height = 0.1f + (255 - wheel.Pedal) / 255f * 2f;
            pedalBar.localScale = new Vector3(0.7f, height, 0.7f);
            pedalBar.position = pedalBase + Vector3.up * (height * 0.5f);
            Stage.SetLabel(pedalBar, "raw pedal " + wheel.Pedal);
        }

        private void AddKartPart(PrimitiveType type, Vector3 offset, Vector3 size, Color color)
        {
            kartParts.Add(Stage.Add(type, offset, size, color));
            kartOffsets.Add(offset);
        }

        private void PlaceKart(float offset, float distance)
        {
            var at = new Vector3(offset, 0f, StartZ + distance);
            for (int i = 0; i < kartParts.Count; i++) kartParts[i].position = at + kartOffsets[i];
            Stage.SetLabel(kartParts[2], "");
        }
    }
}
