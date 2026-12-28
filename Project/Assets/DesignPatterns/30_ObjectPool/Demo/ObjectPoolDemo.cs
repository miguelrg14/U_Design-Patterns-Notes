using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D30_ObjectPool
{
    /// <summary>A spinning turret fires without pause, with new bullets or with pooled ones.</summary>
    public sealed partial class ObjectPoolDemo : DemoBase
    {
        private const int Capacity = 40;
        private const float RateStep = 8f, MaxRate = 32f;
        private const float StepSeconds = 1f / 60f;
        private const int DrawnWaste = 180;
        private const int DrawnTrail = 8;
        private const float TurretX = -1.6f, StoreX = 4.6f;

        private static readonly Color floorColor = DemoUI.Hex(0x343A4E);
        private static readonly Color padColor = DemoUI.Hex(0x4A5270);
        private static readonly Color baseColor = DemoUI.Hex(0x1C1F2B);
        private static readonly Color turretColor = DemoUI.Hex(0x3E7C8C);
        private static readonly Color bulletColor = DemoUI.Hex(0xF2C14E);
        private static readonly Color trailColor = DemoUI.Hex(0xB0673A);
        private static readonly Color wasteColor = DemoUI.Hex(0x8A8F9C);
        private static readonly Color slotColor = DemoUI.Hex(0x161922);

        private readonly List<Matrix4x4> bullets = new List<Matrix4x4>();
        private readonly List<Matrix4x4> trails = new List<Matrix4x4>();
        private readonly List<Matrix4x4> waste = new List<Matrix4x4>();
        private readonly List<Matrix4x4> rack = new List<Matrix4x4>();
        private NaiveGun naive;
        private PooledGun pooled;
        private System.Random random;
        private Transform barrel, sign;
        private float rate = 24f;
        private float clock, shotClock, angle;
        private bool firing = true;
        private bool skipping;

        private Gun Active => Mode == DemoMode.With ? pooled : (Gun)naive;

        protected override void Build(DemoMode mode)
        {
            bool with = mode == DemoMode.With;
            naive = with ? null : new NaiveGun();
            pooled = with ? new PooledGun(new BulletPool(Capacity)) : null;
            random = new System.Random(30);
            clock = shotClock = angle = 0f;
            firing = true;
            skipping = false;
            rate = 24f;
            bullets.Clear();
            trails.Clear();
            waste.Clear();
            rack.Clear();

            Stage.Add(PrimitiveType.Cube, new Vector3(0.4f, -0.2f, 0f), new Vector3(12.4f, 0.3f, 8.4f), floorColor);
            Stage.Add(PrimitiveType.Cylinder, new Vector3(TurretX, -0.02f, 0f), new Vector3(6.8f, 0.03f, 6.8f), padColor);
            Stage.Add(PrimitiveType.Cylinder, new Vector3(TurretX, 0.25f, 0f), new Vector3(1.5f, 0.25f, 1.5f), baseColor);
            Stage.Add(PrimitiveType.Sphere, new Vector3(TurretX, 0.65f, 0f), Vector3.one, turretColor, "turret");
            barrel = Stage.Add(PrimitiveType.Cube, Vector3.zero, new Vector3(0.28f, 0.28f, 1f), turretColor);
            PointBarrel();

            Stage.Add(PrimitiveType.Cube, new Vector3(StoreX, 0.02f, 0f), new Vector3(2.9f, 0.1f, 4.2f), baseColor);
            if (with)
            {
                for (int i = 0; i < Capacity; i++)
                    Stage.Add(PrimitiveType.Cube, Slot(i) + Vector3.down * 0.1f, new Vector3(0.4f, 0.06f, 0.4f), slotColor);
            }
            else
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Stage.Add(PrimitiveType.Cube, new Vector3(StoreX + side * 1.45f, 0.35f, 0f), new Vector3(0.1f, 0.7f, 4.2f), wasteColor);
                    Stage.Add(PrimitiveType.Cube, new Vector3(StoreX, 0.35f, side * 2.1f), new Vector3(3f, 0.7f, 0.1f), wasteColor);
                }
            }

            // The label hangs on a sign behind the store, so that it hides no bullet
            sign = Stage.Add(PrimitiveType.Cube, new Vector3(StoreX, 0.9f, 2.5f), new Vector3(2.4f, 0.5f, 0.1f), padColor);

            Stage.Crowd(PrimitiveType.Sphere, bulletColor, bullets);
            Stage.Crowd(PrimitiveType.Sphere, trailColor, trails);
            Stage.Crowd(PrimitiveType.Sphere, wasteColor, waste);
            Stage.Crowd(PrimitiveType.Sphere, bulletColor, rack);
            Stage.Frame(new Vector3(0.4f, 0.8f, 0f), 10f, 40f);
            Show();
        }

        protected override void Tick(float dt)
        {
            // Fixed steps, so that every run fires the same shots
            clock += Mathf.Min(dt, 0.1f);
            while (clock >= StepSeconds)
            {
                clock -= StepSeconds;
                Step();
            }
            Show();
        }

        protected override void DrawControls()
        {
            Slider("Shots per second", rate, RateStep, MaxRate, value => rate = Mathf.Round(value / RateStep) * RateStep);
            Toggle("Fire", firing, value => firing = value);
        }

        protected override void Showcase()
        {
            rate = 24f;
            firing = true;
        }

        private void Step()
        {
            Active.Advance(StepSeconds);
            if (!firing) return;
            shotClock += rate * StepSeconds;
            if (shotClock < 1f) return;
            shotClock -= 1f;

            angle += 0.42f;
            PointBarrel();
            float speed = 1.9f + 0.4f * (float)random.NextDouble();
            float x = Mathf.Sin(angle), z = Mathf.Cos(angle);
            bool shot = Active.Fire(TurretX + x, 1f, z, x * speed, 6f, z * speed);
            if (!shot)
            {
                if (!skipping) Log("Pool empty: shots are skipped", LogKind.Bad);
                skipping = true;
            }
            else skipping = false;

            Flash(Active);
            if (Mode == DemoMode.With) Flash(pooled.Pool);
            if (shot) Flash(nameof(Bullet));
            Flash(nameof(Gun));
        }

        private void PointBarrel()
        {
            var direction = new Vector3(Mathf.Sin(angle), 0.6f, Mathf.Cos(angle)).normalized;
            barrel.position = new Vector3(TurretX, 0.75f, 0f) + direction * 0.7f;
            barrel.rotation = Quaternion.LookRotation(direction);
        }

        private void Show()
        {
            bullets.Clear();
            trails.Clear();
            foreach (Bullet bullet in Active.Live)
            {
                bullets.Add(Ball(new Vector3(bullet.X, bullet.Y, bullet.Z), 0.24f));
                for (int i = 2; i < Mathf.Min(bullet.TrailCount, DrawnTrail); i += 2)
                    trails.Add(Ball(new Vector3(bullet.Trail[i * 3], bullet.Trail[i * 3 + 1], bullet.Trail[i * 3 + 2]), 0.11f));
            }

            Metric("bullets fired", Active.Fired.ToString());
            if (Mode == DemoMode.With)
            {
                BulletPool pool = pooled.Pool;
                rack.Clear();
                for (int i = 0; i < Capacity; i++)
                    if (pool.IsFree(i)) rack.Add(Ball(Slot(i), 0.3f));
                Stage.SetLabel(sign, "pool: " + pool.Free + " of " + Capacity + " free");
                Metric("objects created", pool.Created.ToString());
                Metric("waste (estimated)", "0 KB");
                Metric("shots skipped", pooled.Skipped.ToString(), pooled.Skipped > 0);
                return;
            }

            while (waste.Count < Mathf.Min(naive.Dead, DrawnWaste)) waste.Add(Ball(Heap(waste.Count), 0.34f));
            Stage.SetLabel(sign, "waste: " + naive.Dead + " bullets");
            Metric("objects created", naive.Created.ToString(), true);
            Metric("waste (estimated)", naive.Dead * Bullet.SizeBytes / 1024 + " KB", naive.Dead > 0);
            Metric("shots skipped", "0");
        }

        private static Matrix4x4 Ball(Vector3 position, float size) =>
            Matrix4x4.TRS(position, Quaternion.identity, Vector3.one * size);

        private static Vector3 Slot(int index) =>
            new Vector3(StoreX + (index % 5 - 2) * 0.52f, 0.25f, (index / 5 - 3.5f) * 0.48f);

        // Layers of 6 x 8, shifted a little so that it looks thrown in
        private static Vector3 Heap(int index)
        {
            int layer = index / 48, cell = index % 48;
            float shift = (index * 37 % 11 - 5) * 0.02f;
            return new Vector3(StoreX + (cell % 6 - 2.5f) * 0.45f + shift, 0.2f + layer * 0.27f,
                (cell / 6 - 3.5f) * 0.48f - shift);
        }
    }
}
