using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D14_Decorator
{
    /// <summary>Enchantments stacked on a sword, tried on a dummy.</summary>
    public sealed partial class DecoratorDemo : DemoBase
    {
        private const int MaxLayers = 5;
        private const float DummyLife = 100f;
        private const float BarHeight = 3f;
        private const float SwordX = -2.2f;
        private const float DummyX = 2.4f;
        private const float BarX = 3.8f;

        private enum Kind { Sharpen, Fire, Double }

        private static readonly string[] kindNames = { "Sharpen", "Fire", "Double" };
        private static readonly Color[] kindColors = { DemoUI.Hex(0x7FD0F0), DemoUI.Hex(0xE8663D), DemoUI.Hex(0xC77DFF) };
        private static readonly Color woodColor = DemoUI.Hex(0x8A6239);
        private static readonly Color strawColor = DemoUI.Hex(0xD8B45A);
        private static readonly Color lifeColor = DemoUI.Hex(0x6ECDA5);

        private readonly List<Kind> layers = new List<Kind>();
        private readonly List<List<Transform>> shells = new List<List<Transform>>();
        private IAttack attack;
        private NaiveSword naive;
        private Transform dummy, head, bar, blade;
        private int strikes;

        protected override void Build(DemoMode mode)
        {
            layers.Clear();
            shells.Clear();
            strikes++;
            attack = new Sword();
            naive = mode == DemoMode.Without ? new NaiveSword() : null;

            Stage.Add(PrimitiveType.Cube, new Vector3(0.3f, -0.2f, 0f), new Vector3(9f, 0.4f, 4.4f), DemoUI.Hex(0x3A3F4F));

            // Sword standing in a stone
            Stage.Add(PrimitiveType.Cylinder, new Vector3(SwordX, 0.2f, 0f), new Vector3(1.2f, 0.2f, 1.2f), DemoUI.Hex(0x565C6B));
            blade = Stage.Add(PrimitiveType.Cube, new Vector3(SwordX, 1.4f, 0f), new Vector3(0.3f, 2f, 0.1f), DemoUI.Hex(0xC9CEDA));
            Stage.Add(PrimitiveType.Cube, new Vector3(SwordX, 2.48f, 0f), new Vector3(1f, 0.16f, 0.2f), DemoUI.Hex(0xD1A23F));
            Stage.Add(PrimitiveType.Cylinder, new Vector3(SwordX, 2.82f, 0f), new Vector3(0.16f, 0.26f, 0.16f), woodColor);
            Stage.Add(PrimitiveType.Sphere, new Vector3(SwordX, 3.14f, 0f), new Vector3(0.26f, 0.26f, 0.26f), DemoUI.Hex(0xD1A23F));

            Stage.Add(PrimitiveType.Cylinder, new Vector3(DummyX, 0.5f, 0f), new Vector3(0.22f, 0.5f, 0.22f), woodColor);
            dummy = Stage.Add(PrimitiveType.Capsule, new Vector3(DummyX, 1.6f, 0f), new Vector3(0.9f, 0.65f, 0.7f), strawColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(DummyX, 1.85f, 0f), new Vector3(1.9f, 0.18f, 0.18f), woodColor);
            head = Stage.Add(PrimitiveType.Sphere, new Vector3(DummyX, 2.65f, 0f), new Vector3(0.6f, 0.6f, 0.6f), strawColor, "dummy");

            Stage.Add(PrimitiveType.Cube, new Vector3(BarX, BarHeight * 0.5f, 0.1f), new Vector3(0.45f, BarHeight, 0.1f), DemoUI.Hex(0x5A2A30));
            bar = Stage.Add(PrimitiveType.Cube, Vector3.zero, Vector3.one, lifeColor);
            SetLife(DummyLife);

            Stage.Frame(new Vector3(0.3f, 2f, 0f), 6f, 20f);
            ShowMetric();
        }

        protected override void DrawControls()
        {
            bool room = layers.Count < MaxLayers;
            Button("Add Sharpen", () => Add(Kind.Sharpen), room);
            Button("Add Fire", () => Add(Kind.Fire), room);
            Button("Add Double", () => Add(Kind.Double), room);
            Button("Remove last", RemoveLast, layers.Count > 0);
            Button("Strike", Strike);
        }

        protected override void Showcase()
        {
            Add(Kind.Sharpen);
            Add(Kind.Sharpen);
            Add(Kind.Double);
            Strike();
        }

        private void Add(Kind kind)
        {
            if (layers.Count >= MaxLayers) return;
            layers.Add(kind);
            attack = Wrap(attack, kind);
            if (Mode == DemoMode.Without) SetFlags();
            AddShell(kind);
            ShowMetric();

            bool lost = Mode == DemoMode.Without && layers.IndexOf(kind) < layers.Count - 1;
            if (lost) Log(kindNames[(int)kind] + " again: the flag was already set", LogKind.Bad);
            else Log(kindNames[(int)kind] + " added");
        }

        private void RemoveLast()
        {
            if (layers.Count == 0) return;
            layers.RemoveAt(layers.Count - 1);
            attack = ((Enchantment)attack).Inner;
            if (Mode == DemoMode.Without) SetFlags();
            foreach (Transform part in shells[shells.Count - 1]) Stage.Remove(part);
            shells.RemoveAt(shells.Count - 1);
            ShowMetric();
            Log("last layer removed");
        }

        private void Strike()
        {
            int strike = ++strikes;
            bool with = Mode == DemoMode.With;
            DamageReport report = with ? attack.Strike() : naive.Strike();
            int expected = attack.Strike().Total;
            SetLife(DummyLife);
            Stage.Punch(blade);

            for (int i = 0; i < report.Lines.Count; i++)
            {
                DamageLine line = report.Lines[i];
                Stage.After(0.25f * (i + 1), () =>
                {
                    if (strike != strikes) return;
                    if (with) Flash(line.Source);
                    else Flash(naive);
                    SetLife(DummyLife - line.Total);
                    Stage.Punch(dummy);
                    Stage.Punch(head);
                    Log(line.Source + ": " + line.Total);
                });
            }
            Stage.After(0.25f * (report.Lines.Count + 1), () =>
            {
                if (strike != strikes) return;
                Log("hit for " + report.Total + (report.Total == expected ? "" : ", expected " + expected),
                    report.Total == expected ? LogKind.Good : LogKind.Bad);
            });
        }

        private static IAttack Wrap(IAttack inner, Kind kind)
        {
            if (kind == Kind.Sharpen) return new Sharpen(inner);
            if (kind == Kind.Fire) return new FireEdge(inner);
            return new DoubleStrike(inner);
        }

        private void SetFlags()
        {
            naive.Sharpened = layers.Contains(Kind.Sharpen);
            naive.Burning = layers.Contains(Kind.Fire);
            naive.Doubled = layers.Contains(Kind.Double);
        }

        // The decorator chain is the reference in both modes: it is what the player asked for
        private void ShowMetric()
        {
            int damage = Mode == DemoMode.With ? attack.Strike().Total : naive.Strike().Total;
            int expected = attack.Strike().Total;
            Metric("damage / expected", damage + " / " + expected, damage != expected);
        }

        // A wire frame around everything wrapped so far
        private void AddShell(Kind kind)
        {
            int depth = shells.Count;
            float half = 0.65f + depth * 0.2f;
            float deep = 0.35f + depth * 0.12f;
            float bottom = 0.42f;
            float top = 3.35f + depth * 0.27f;
            Color color = kindColors[(int)kind];
            var parts = new List<Transform>();

            for (int z = -1; z <= 1; z += 2)
            {
                var a = new Vector3(SwordX - half, bottom, z * deep);
                var b = new Vector3(SwordX + half, bottom, z * deep);
                var c = new Vector3(SwordX + half, top, z * deep);
                var d = new Vector3(SwordX - half, top, z * deep);
                parts.Add(Stage.Line(a, b, color));
                parts.Add(Stage.Line(b, c, color));
                parts.Add(Stage.Line(c, d, color));
                parts.Add(Stage.Line(d, a, color));
            }
            for (int x = -1; x <= 1; x += 2)
            {
                var corner = new Vector3(SwordX + x * half, top, -deep);
                parts.Add(Stage.Line(corner, corner + Vector3.forward * deep * 2f, color));
            }
            // Tags alternate sides so that they do not cover each other
            var tag = new Vector3(SwordX + (depth % 2 == 0 ? -half : half), top, -deep);
            parts.Add(Stage.Add(PrimitiveType.Cube, tag, new Vector3(0.14f, 0.14f, 0.14f), color, kindNames[(int)kind]));
            shells.Add(parts);
        }

        private void SetLife(float life)
        {
            life = Mathf.Max(0f, life);
            float height = Mathf.Max(0.02f, BarHeight * life / DummyLife);
            bar.localScale = new Vector3(0.45f, height, 0.2f);
            bar.position = new Vector3(BarX, height * 0.5f, 0f);
            Stage.SetLabel(bar, "HP " + life);
        }
    }
}
