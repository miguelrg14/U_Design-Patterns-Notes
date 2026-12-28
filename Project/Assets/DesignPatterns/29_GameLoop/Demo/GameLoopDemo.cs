using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D29_GameLoop
{
    /// <summary>The same cannon shot on three computers with different frame rates.</summary>
    public sealed partial class GameLoopDemo : DemoBase
    {
        // Slow motion, so that each frame of the slow lane can be seen
        private const float PlaySpeed = 0.5f;
        private const float LaneGap = 4.5f;

        private static readonly string[] choices = { "30 fps", "10 fps", "7 fps" };
        private static readonly int[] slowRates = { 30, 10, 7 };
        private static readonly Color grassColor = DemoUI.Hex(0x34452F);
        private static readonly Color laneColor = DemoUI.Hex(0x4B4F5C);
        private static readonly Color wallColor = DemoUI.Hex(0xC9A27A);
        private static readonly Color cannonColor = DemoUI.Hex(0x1C1F2B);
        private static readonly Color wheelColor = DemoUI.Hex(0x7A5433);
        private static readonly Color ringColor = DemoUI.Hex(0xE6E9F0);
        private static readonly Color bullColor = DemoUI.Hex(0x3F5F9A);
        private static readonly Color ballColor = DemoUI.Hex(0xF2C14E);
        private static readonly Color stoppedColor = DemoUI.Hex(0x6ECDA5);
        private static readonly Color throughColor = DemoUI.Hex(0xFF4D3D);
        private static readonly Color[] dotColors = { DemoUI.Hex(0x7FB8FF), DemoUI.Hex(0xC79BFF), DemoUI.Hex(0xFFB066) };

        private readonly int[] rates = { 60, 20, 7 };
        private readonly float[] clocks = new float[3];
        private readonly NaiveLoop[] naive = new NaiveLoop[3];
        private readonly FixedLoop[] fixedLoops = new FixedLoop[3];
        private readonly Transform[] balls = new Transform[3];
        private readonly List<Matrix4x4>[] dots = { new List<Matrix4x4>(), new List<Matrix4x4>(), new List<Matrix4x4>() };
        private int slowChoice = 2;
        private bool reported;

        protected override void Build(DemoMode mode)
        {
            rates[2] = slowRates[slowChoice];
            Stage.Add(PrimitiveType.Cube, new Vector3(5.7f, -0.35f, 0f), new Vector3(14.8f, 0.4f, 12.6f), grassColor);
            for (int i = 0; i < 3; i++)
            {
                float z = Z(i);
                Stage.Add(PrimitiveType.Cube, new Vector3(5.7f, -0.12f, z), new Vector3(14f, 0.08f, 2f), laneColor);
                Stage.Add(PrimitiveType.Cylinder, new Vector3(0f, 0.3f, z - 0.45f), new Vector3(0.7f, 0.1f, 0.7f), wheelColor)
                    .rotation = Quaternion.Euler(90f, 0f, 0f);
                Transform barrel = Stage.Add(PrimitiveType.Cylinder, new Vector3(-0.1f, 0.25f, z), new Vector3(0.45f, 0.55f, 0.45f), cannonColor);
                barrel.rotation = Quaternion.Euler(0f, 0f, -52f);
                Stage.Add(PrimitiveType.Cube, new Vector3(-1f, 0.1f, z), new Vector3(0.6f, 0.3f, 0.6f), dotColors[i], rates[i] + " fps");
                Stage.Add(PrimitiveType.Cube, new Vector3(Shot.WallX + Shot.WallThickness * 0.5f, Shot.WallHeight * 0.5f, z),
                    new Vector3(Shot.WallThickness, Shot.WallHeight, 1.6f), wallColor);
                Stage.Add(PrimitiveType.Cylinder, new Vector3(11.7f, -0.06f, z), new Vector3(1.3f, 0.02f, 1.3f), ringColor);
                Stage.Add(PrimitiveType.Cylinder, new Vector3(11.7f, -0.04f, z), new Vector3(0.6f, 0.02f, 0.6f), bullColor);
                balls[i] = Stage.Add(PrimitiveType.Sphere, new Vector3(0f, 0f, z), Vector3.one * 0.4f, ballColor);
                Stage.Crowd(PrimitiveType.Sphere, dotColors[i], dots[i]);
            }
            Stage.Frame(new Vector3(5.7f, 0.6f, 0f), 11.6f, 40f);
            Fire();
        }

        protected override void Tick(float dt)
        {
            bool done = true;
            for (int i = 0; i < 3; i++)
            {
                float frame = 1f / rates[i];
                clocks[i] += Mathf.Min(dt, 0.1f) * PlaySpeed;
                // Each lane is a slow computer: it only simulates and redraws once per frame of its own
                while (clocks[i] >= frame && !ShotOf(i).Done)
                {
                    clocks[i] -= frame;
                    Frame(i, frame);
                }
                done &= ShotOf(i).Done;
            }
            if (done && !reported) Report();
            ShowSteps();
        }

        protected override void DrawControls()
        {
            Button("Fire", Fire);
            Choice("Slow lane", slowChoice, choices, value =>
            {
                slowChoice = value;
                Rebuild();
            });
        }

        protected override void Showcase() => Fire();

        private void Fire()
        {
            reported = false;
            for (int i = 0; i < 3; i++)
            {
                naive[i] = Mode == DemoMode.Without ? new NaiveLoop() : null;
                fixedLoops[i] = Mode == DemoMode.With ? new FixedLoop() : null;
                clocks[i] = 0f;
                dots[i].Clear();
                balls[i].position = new Vector3(0f, 0f, Z(i));
                Stage.Tint(balls[i], ballColor);
            }
            Metric("landing spread", "-");
            ShowSteps();
        }

        private Shot ShotOf(int lane) => Mode == DemoMode.With ? fixedLoops[lane].Shot : naive[lane].Shot;

        private void Frame(int lane, float seconds)
        {
            Vector3 point;
            if (Mode == DemoMode.With)
            {
                FixedLoop loop = fixedLoops[lane];
                loop.Frame(seconds);
                point = new Vector3(loop.DrawnX, loop.DrawnY, Z(lane));
                Flash(loop);
            }
            else
            {
                naive[lane].Frame(seconds);
                point = new Vector3(naive[lane].Shot.X, naive[lane].Shot.Y, Z(lane));
                Flash(naive[lane]);
            }
            Shot shot = ShotOf(lane);
            Flash(shot);
            balls[lane].position = point;
            dots[lane].Add(Matrix4x4.TRS(point, Quaternion.identity, Vector3.one * 0.13f));
            if (!shot.Done) return;

            Stage.Tint(balls[lane], shot.HitWall ? stoppedColor : throughColor);
            Log(rates[lane] + " fps: " + (shot.HitWall ? "stopped by the wall at height " + shot.Y.ToString("0.00") + " m"
                : "went through the wall, landed at " + shot.X.ToString("0.00") + " m"), shot.HitWall ? LogKind.Good : LogKind.Bad);
        }

        private void Report()
        {
            reported = true;
            float spread = 0f;
            for (int i = 0; i < 3; i++)
            {
                Shot a = ShotOf(i), b = ShotOf((i + 1) % 3);
                spread = Mathf.Max(spread, Vector2.Distance(new Vector2(a.X, a.Y), new Vector2(b.X, b.Y)));
            }
            Metric("landing spread", spread.ToString("0.00") + " m", spread > 0.01f);
        }

        private void ShowSteps() =>
            Metric("steps per lane", ShotOf(0).Steps + " / " + ShotOf(1).Steps + " / " + ShotOf(2).Steps);

        private static float Z(int lane) => (1 - lane) * LaneGap;
    }
}
