using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D04_InterfaceSegregation
{
    /// <summary>A spell is cast on every prop of a room.</summary>
    public sealed partial class InterfaceSegregationDemo : DemoBase
    {
        private const int Open = 0, Ignite = 1, Break = 2;
        private const float Spacing = 2.8f;

        private static readonly string[] spellNames = { "Open", "Ignite", "Break" };
        private static readonly string[] propNames = { "Chest", "Torch", "Door", "Statue" };
        private static readonly Color floorColor = DemoUI.Hex(0x353A4C);
        private static readonly Color slabColor = DemoUI.Hex(0x454C63);
        private static readonly Color wallColor = DemoUI.Hex(0x2C3142);
        private static readonly Color woodColor = DemoUI.Hex(0x9A6436);
        private static readonly Color darkWoodColor = DemoUI.Hex(0x6E4526);
        private static readonly Color metalColor = DemoUI.Hex(0xD9B45B);
        private static readonly Color stoneColor = DemoUI.Hex(0xA8B0C0);
        private static readonly Color flameColor = DemoUI.Hex(0xFF8A2A);
        private static readonly Color failColor = DemoUI.Hex(0xE0533D);

        private readonly List<Transform>[] parts = { new List<Transform>(), new List<Transform>(), new List<Transform>(), new List<Transform>() };
        private readonly List<Color>[] colors = { new List<Color>(), new List<Color>(), new List<Color>(), new List<Color>() };
        private readonly Transform[] pads = new Transform[4];
        private readonly bool[] lit = new bool[4];
        private readonly bool[] broken = new bool[4];
        private object[] props;
        private INaiveProp[] naiveProps;
        private SpellCaster caster;
        private NaiveSpellCaster naiveCaster;
        private Transform orb;
        private int casts;

        protected override void Build(DemoMode mode)
        {
            bool with = mode == DemoMode.With;
            props = with ? new object[] { new Chest(), new Torch(), new WoodenDoor(), new Statue() } : null;
            naiveProps = with ? null : new INaiveProp[] { new NaiveChest(), new NaiveTorch(), new NaiveDoor(), new NaiveStatue() };
            caster = with ? new SpellCaster() : null;
            naiveCaster = with ? null : new NaiveSpellCaster();
            casts = 0;
            System.Array.Clear(lit, 0, lit.Length);
            System.Array.Clear(broken, 0, broken.Length);

            Box(new Vector3(0f, -0.2f, -0.6f), new Vector3(11.6f, 0.2f, 7.4f), floorColor);
            Box(new Vector3(0f, 1.6f, 3.2f), new Vector3(11.6f, 3.4f, 0.3f), wallColor);
            for (int side = -1; side <= 1; side += 2)
                Box(new Vector3(side * 5.65f, 0.6f, -0.6f), new Vector3(0.3f, 1.4f, 7.4f), wallColor);
            for (int i = 0; i < 4; i++)
            {
                Box(new Vector3(X(i), -0.05f, 0.5f), new Vector3(2.3f, 0.1f, 2.3f), slabColor);
                // Nameplate in front of the prop, so the label does not cover it
                pads[i] = Box(new Vector3(X(i), 0.05f, -1.2f), new Vector3(1.2f, 0.1f, 0.4f), metalColor);
                Stage.SetLabel(pads[i], propNames[i]);
                parts[i].Clear();
                colors[i].Clear();
            }

            // Chest: body, lid, lock
            Part(0, PrimitiveType.Cube, new Vector3(0f, 0.45f, 0.5f), new Vector3(1.6f, 0.9f, 1f), woodColor);
            Part(0, PrimitiveType.Cube, new Vector3(0f, 1.05f, 0.5f), new Vector3(1.7f, 0.3f, 1.1f), darkWoodColor);
            Part(0, PrimitiveType.Cube, new Vector3(0f, 0.7f, -0.05f), new Vector3(0.3f, 0.35f, 0.15f), metalColor);
            // Torch: foot, pole, cup
            Part(1, PrimitiveType.Cylinder, new Vector3(0f, 0.1f, 0.5f), new Vector3(0.8f, 0.1f, 0.8f), stoneColor);
            Part(1, PrimitiveType.Cylinder, new Vector3(0f, 1f, 0.5f), new Vector3(0.2f, 0.9f, 0.2f), darkWoodColor);
            Part(1, PrimitiveType.Cylinder, new Vector3(0f, 1.95f, 0.5f), new Vector3(0.55f, 0.12f, 0.55f), metalColor);
            // Door: panel, knob, two posts
            Part(2, PrimitiveType.Cube, new Vector3(0f, 1.1f, 0.8f), new Vector3(1.3f, 2.2f, 0.2f), woodColor);
            Part(2, PrimitiveType.Sphere, new Vector3(0.4f, 1.1f, 0.65f), Vector3.one * 0.22f, metalColor);
            for (int side = -1; side <= 1; side += 2)
                Part(2, PrimitiveType.Cube, new Vector3(side * 0.8f, 1.2f, 0.8f), new Vector3(0.2f, 2.4f, 0.4f), stoneColor);
            // Statue: pedestal, body, head
            Part(3, PrimitiveType.Cube, new Vector3(0f, 0.3f, 0.5f), new Vector3(1.1f, 0.6f, 1.1f), slabColor * 1.3f);
            Part(3, PrimitiveType.Capsule, new Vector3(0f, 1.25f, 0.5f), new Vector3(0.7f, 0.65f, 0.7f), stoneColor);
            Part(3, PrimitiveType.Sphere, new Vector3(0f, 2.15f, 0.5f), Vector3.one * 0.55f, stoneColor);

            Stage.Add(PrimitiveType.Capsule, new Vector3(0f, 0.65f, -3.1f), new Vector3(0.8f, 0.65f, 0.8f), DemoUI.Hex(0x5B7FD6), "caster");
            Stage.Add(PrimitiveType.Sphere, new Vector3(0f, 1.55f, -3.1f), Vector3.one * 0.55f, DemoUI.Hex(0xE8B894));
            orb = Stage.Add(PrimitiveType.Sphere, new Vector3(0.7f, 1.3f, -3.1f), Vector3.one * 0.3f, metalColor);

            Stage.Frame(new Vector3(0f, 0.6f, -0.3f), 8.8f);
            Metric("failed calls", "0 of 0");
            Metric("stub methods", with ? "0 of 7" : "5 of 12", !with);
        }

        protected override void DrawControls()
        {
            for (int i = 0; i < 3; i++)
            {
                int spell = i;
                Button(spellNames[i] + " all", () => CastAll(spell));
            }
        }

        protected override void Showcase()
        {
            CastAll(Open);
            Stage.After(2.3f, () => CastAll(Ignite));
        }

        private void CastAll(int spell)
        {
            CastReport report;
            if (Mode == DemoMode.With)
            {
                Flash(caster);
                report = spell == Open ? caster.OpenAll(props)
                    : spell == Ignite ? caster.IgniteAll(props)
                    : caster.BreakAll(props);
            }
            else
            {
                Flash(naiveCaster);
                report = spell == Open ? naiveCaster.OpenAll(naiveProps)
                    : spell == Ignite ? naiveCaster.IgniteAll(naiveProps)
                    : naiveCaster.BreakAll(naiveProps);
            }

            casts++;
            for (int i = 0; i < 4; i++) Restore(i);
            Stage.Punch(orb);
            foreach (object prop in report.Affected)
            {
                Flash(prop);
                Animate(IndexOf(prop), spell);
            }
            foreach (object prop in report.Failed)
            {
                Flash(prop);
                Refuse(IndexOf(prop));
                Log(propNames[IndexOf(prop)] + ": " + spellNames[spell] + " not supported", LogKind.Bad);
            }

            int failed = report.Failed.Count;
            Metric("failed calls", failed + " of " + report.Calls, failed > 0);
            Log(spellNames[spell] + " all: " + report.Calls + " calls, " + failed + " failed",
                failed > 0 ? LogKind.Bad : LogKind.Good);
        }

        private int IndexOf(object prop) =>
            System.Array.IndexOf(Mode == DemoMode.With ? props : (object[])naiveProps, prop);

        private void Animate(int index, int spell)
        {
            List<Transform> body = parts[index];
            float x = X(index);
            foreach (Transform part in body) Stage.Punch(part);
            // Rubble does not open, burn or break again
            if (broken[index]) return;
            if (spell == Open && index == 0)
            {
                Stage.Move(body[1], new Vector3(x, 1.5f, 1.1f), 0.4f);
            }
            else if (spell == Open)
            {
                Stage.Move(body[0], new Vector3(x - 1f, 1.1f, 1.05f), 0.4f);
                Stage.Move(body[1], new Vector3(x - 0.6f, 1.1f, 0.9f), 0.4f);
            }
            else if (spell == Ignite)
            {
                if (lit[index]) return;
                lit[index] = true;
                float y = index == 1 ? 2.35f : 2.55f;
                float z = index == 1 ? 0.5f : 0.8f;
                Transform flame = Stage.Add(PrimitiveType.Sphere, new Vector3(x, y, z), new Vector3(0.55f, 0.75f, 0.55f), flameColor);
                Stage.Punch(flame);
            }
            else
            {
                broken[index] = true;
                for (int i = 0; i < body.Count; i++)
                    Stage.Move(body[i], new Vector3(x + (i % 2 == 0 ? -1f : 1f) * (0.35f + i * 0.13f), 0.2f, -0.2f - i * 0.2f), 0.4f);
            }
        }

        private void Refuse(int index)
        {
            int cast = casts;
            foreach (Transform part in parts[index])
            {
                Stage.Tint(part, failColor);
                Stage.Punch(part);
            }
            Stage.SetLabel(pads[index], propNames[index] + ": not supported");
            Stage.After(1.2f, () =>
            {
                // A later cast owns the colours now
                if (cast != casts) return;
                Restore(index);
            });
        }

        private void Restore(int index)
        {
            for (int i = 0; i < parts[index].Count; i++) Stage.Tint(parts[index][i], colors[index][i]);
            Stage.SetLabel(pads[index], propNames[index]);
        }

        private void Part(int prop, PrimitiveType type, Vector3 offset, Vector3 size, Color color)
        {
            parts[prop].Add(Stage.Add(type, offset + Vector3.right * X(prop), size, color));
            colors[prop].Add(color);
        }

        private Transform Box(Vector3 position, Vector3 size, Color color) =>
            Stage.Add(PrimitiveType.Cube, position, size, color);

        private static float X(int prop) => (prop - 1.5f) * Spacing;
    }
}
