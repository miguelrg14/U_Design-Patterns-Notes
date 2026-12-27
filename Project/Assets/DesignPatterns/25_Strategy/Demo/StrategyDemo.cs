using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D25_Strategy
{
    /// <summary>A veteran tower changes its targeting rule in the middle of a battle.</summary>
    public sealed partial class StrategyDemo : DemoBase
    {
        private const float Range = 3.4f, Reload = 0.45f;
        private const int Pips = 12;

        private static readonly string[] ruleNames = { "Nearest", "Weakest", "Fastest" };
        private static readonly Vector3[] path =
        {
            new Vector3(-5.5f, 0f, -2.4f), new Vector3(-2.4f, 0f, -2.4f), new Vector3(-2.4f, 0f, 1.8f),
            new Vector3(2.4f, 0f, 1.8f), new Vector3(2.4f, 0f, -2.4f), new Vector3(5.5f, 0f, -2.4f)
        };
        // Health and speed of each kind of creep
        private static readonly int[] healths = { 24, 55, 110 };
        private static readonly float[] speeds = { 2f, 1.2f, 0.7f };
        private static readonly Color[] kindColors = { DemoUI.Hex(0xF2D14E), DemoUI.Hex(0x5CC27A), DemoUI.Hex(0x8A5CC2) };

        private static readonly Color grassColor = DemoUI.Hex(0x2F5240);
        private static readonly Color pathColor = DemoUI.Hex(0x8B7355);
        private static readonly Color rangeColor = DemoUI.Hex(0x3F6E55);
        private static readonly Color stoneColor = DemoUI.Hex(0x9AA0AE);
        private static readonly Color roofColor = DemoUI.Hex(0xB5473A);
        private static readonly Color shotColor = DemoUI.Hex(0xFFF2B0);
        private static readonly Color goldColor = DemoUI.Hex(0xF2C14E);
        private static readonly Color emptyColor = DemoUI.Hex(0x333B4F);
        private static readonly Color trunkColor = DemoUI.Hex(0x6B4A32);
        private static readonly Color leafColor = DemoUI.Hex(0x3F7A4A);

        private readonly List<Creep> creeps = new List<Creep>();
        private readonly List<float> travelled = new List<float>();
        private readonly List<Transform> bodies = new List<Transform>();
        private readonly Transform[] pips = new Transform[Pips];
        private Tower tower;
        private NaiveTower naive;
        private Transform top, beam;
        private System.Random random;
        private float cooldown;
        private int rule;
        private bool running;

        private int Kills => Mode == DemoMode.With ? tower.Kills : naive.Kills;

        protected override void Build(DemoMode mode)
        {
            random = new System.Random(7);
            tower = null;
            naive = null;
            rule = 0;
            running = false;
            cooldown = 0f;
            creeps.Clear();
            travelled.Clear();
            bodies.Clear();
            if (mode == DemoMode.With) tower = new Tower(0f, -0.6f, Range, Targeting(0));
            else naive = NewNaive(0);

            BuildScene();
            for (int i = 0; i < 9; i++) Spawn(i % 3, 3.2f + i * 1.5f);
            Stage.Frame(new Vector3(0f, 0.3f, -0.3f), 8.4f);
            ShowTower();
            Metric("kills kept", "-");
        }

        protected override void Tick(float dt)
        {
            if (!running) return;
            for (int i = 0; i < creeps.Count; i++)
            {
                travelled[i] += creeps[i].Speed * dt;
                if (travelled[i] > PathLength()) travelled[i] = 0f;
                Put(i);
            }
            cooldown -= dt;
            if (cooldown > 0f) return;
            cooldown = Reload;
            Shoot();
        }

        protected override void DrawControls()
        {
            Choice("Targeting", rule, ruleNames, SetRule);
            Button(running ? "Pause creeps" : "Start creeps", () => running = !running);
        }

        protected override void Showcase()
        {
            // Creeps weak enough to fall to one shot each, so that both modes reach seven kills
            foreach (Creep creep in creeps) creep.Health = Tower.BaseDamage;
            for (int i = 0; i < creeps.Count; i++) Resize(i);
            for (int i = 0; i < 7; i++) Stage.After(0.15f * i, Shoot);
            Stage.After(1.4f, () => SetRule(1));
            Stage.After(2f, Shoot);
            Stage.After(2.95f, Shoot);
        }

        private void SetRule(int value)
        {
            int before = Kills;
            rule = value;
            if (Mode == DemoMode.With)
            {
                tower.Targeting = Targeting(value);
                Flash(tower);
                Flash(tower.Targeting);
            }
            else
            {
                naive = NewNaive(value);
                Flash(naive);
            }
            Stage.Punch(top);
            ShowTower();
            Metric("kills kept", Kills + " of " + before, Kills < before);
            Log(ruleNames[value] + " first: " + Kills + " of " + before + " kills kept",
                Kills < before ? LogKind.Bad : LogKind.Good);
        }

        private void Shoot()
        {
            Shot shot = Mode == DemoMode.With ? tower.Shoot(creeps) : naive.Shoot(creeps);
            if (shot == null) return;
            if (Mode == DemoMode.With)
            {
                Flash(tower);
                Flash(tower.Targeting);
            }
            else Flash(naive);

            int i = creeps.IndexOf(shot.Target);
            Stage.Stretch(beam, top.position, bodies[i].position, 0.1f);
            Stage.After(0.12f, () => Stage.Stretch(beam, Vector3.down * 3f, Vector3.down * 3f));
            if (shot.Killed)
            {
                Log(ruleNames[rule] + " shot kills, " + Kills + " kills");
                Replace(i);
            }
            else
            {
                Resize(i);
                Stage.Punch(bodies[i]);
            }
            ShowTower();
        }

        private void Spawn(int kind, float distance)
        {
            creeps.Add(new Creep(0f, 0f, healths[kind], speeds[kind]));
            travelled.Add(distance);
            bodies.Add(Stage.Add(PrimitiveType.Sphere, Vector3.zero, Vector3.one, kindColors[kind]));
            Resize(creeps.Count - 1);
        }

        private void Replace(int i)
        {
            Stage.Remove(bodies[i]);
            creeps.RemoveAt(i);
            travelled.RemoveAt(i);
            bodies.RemoveAt(i);
            // A new one comes in at the start of the path
            Spawn(random.Next(3), 0f);
        }

        private void Resize(int i)
        {
            bodies[i].localScale = Vector3.one * (0.35f + creeps[i].Health * 0.005f);
            Put(i);
        }

        private void Put(int i)
        {
            float left = travelled[i];
            Vector3 at = path[0];
            for (int s = 1; s < path.Length; s++)
            {
                float length = Vector3.Distance(path[s - 1], path[s]);
                at = Vector3.Lerp(path[s - 1], path[s], left / length);
                if (left <= length) break;
                left -= length;
            }
            creeps[i].X = at.x;
            creeps[i].Z = at.z;
            bodies[i].position = at + Vector3.up * (bodies[i].localScale.y * 0.5f);
        }

        private static float PathLength()
        {
            float length = 0f;
            for (int s = 1; s < path.Length; s++) length += Vector3.Distance(path[s - 1], path[s]);
            return length;
        }

        private void ShowTower()
        {
            for (int i = 0; i < Pips; i++) Stage.Tint(pips[i], i < Kills ? goldColor : emptyColor);
            int damage = Mode == DemoMode.With ? tower.Damage : naive.Damage;
            Stage.SetLabel(top, ruleNames[rule] + ": " + Kills + " kills, damage " + damage);
            Metric("kills", Kills.ToString());
            Metric("veteran bonus", "+" + (damage - Tower.BaseDamage));
        }

        private static ITargeting Targeting(int value) =>
            value == 0 ? new NearestFirst() : value == 1 ? (ITargeting)new WeakestFirst() : new FastestFirst();

        private static NaiveTower NewNaive(int value)
        {
            if (value == 0) return new NaiveNearestTower(0f, -0.6f, Range);
            if (value == 1) return new NaiveWeakestTower(0f, -0.6f, Range);
            return new NaiveFastestTower(0f, -0.6f, Range);
        }

        private void BuildScene()
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.25f, 0f), new Vector3(11.6f, 0.3f, 8f), grassColor);
            Stage.Add(PrimitiveType.Cylinder, new Vector3(0f, -0.1f, -0.6f), new Vector3(Range * 2f, 0.02f, Range * 2f), rangeColor);
            for (int s = 1; s < path.Length; s++)
            {
                Vector3 along = path[s] - path[s - 1];
                Stage.Add(PrimitiveType.Cube, (path[s] + path[s - 1]) * 0.5f + Vector3.down * 0.06f,
                    new Vector3(Mathf.Abs(along.x) + 0.8f, 0.04f + s * 0.002f, Mathf.Abs(along.z) + 0.8f), pathColor);
            }
            foreach (Vector3 tree in new[] { new Vector3(-4.6f, 0f, 2.8f), new Vector3(-4.2f, 0f, 0.4f),
                new Vector3(4.6f, 0f, 2.8f), new Vector3(4.3f, 0f, 0.2f), new Vector3(0f, 0f, 3.4f) })
            {
                Stage.Add(PrimitiveType.Cylinder, tree + Vector3.up * 0.3f, new Vector3(0.25f, 0.35f, 0.25f), trunkColor);
                Stage.Add(PrimitiveType.Sphere, tree + Vector3.up * 1.05f, Vector3.one, leafColor);
            }

            Vector3 foot = new Vector3(0f, 0f, -0.6f);
            Stage.Add(PrimitiveType.Cylinder, foot + Vector3.up * 0.2f, new Vector3(1.6f, 0.2f, 1.6f), stoneColor);
            Stage.Add(PrimitiveType.Cylinder, foot + Vector3.up * 1f, new Vector3(0.9f, 0.7f, 0.9f), stoneColor);
            Stage.Add(PrimitiveType.Cylinder, foot + Vector3.up * 1.8f, new Vector3(1.4f, 0.15f, 1.4f), stoneColor);
            top = Stage.Add(PrimitiveType.Sphere, foot + Vector3.up * 2.25f, Vector3.one * 0.75f, roofColor);
            // One lamp per kill around the foot of the tower
            for (int i = 0; i < Pips; i++)
            {
                float angle = i * Mathf.PI * 2f / Pips;
                pips[i] = Stage.Add(PrimitiveType.Sphere, foot + new Vector3(Mathf.Sin(angle) * 1.05f, 0.15f, -Mathf.Cos(angle) * 1.05f),
                    Vector3.one * 0.3f, emptyColor);
            }
            beam = Stage.Line(Vector3.down * 3f, Vector3.down * 3f, shotColor, 0.1f);
        }
    }
}
