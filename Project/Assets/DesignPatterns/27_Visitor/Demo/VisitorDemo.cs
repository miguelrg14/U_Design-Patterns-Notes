using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D27_Visitor
{
    /// <summary>An inspector walks the base and writes a report about every item.</summary>
    public sealed partial class VisitorDemo : DemoBase
    {
        private const int MaxItems = 6;
        private const float Spacing = 1.85f, StepSeconds = 0.4f;

        private static readonly Color floorColor = DemoUI.Hex(0x3B4152);
        private static readonly Color wallColor = DemoUI.Hex(0x282C3A);
        private static readonly Color padColor = DemoUI.Hex(0x525A72);
        private static readonly Color woodColor = DemoUI.Hex(0xA87B4F);
        private static readonly Color bandColor = DemoUI.Hex(0x6B4A32);
        private static readonly Color gunColor = DemoUI.Hex(0x6E8FB5);
        private static readonly Color barrelColor = DemoUI.Hex(0x2E3446);
        private static readonly Color armorColor = DemoUI.Hex(0xD9B45A);
        private static readonly Color inspectorColor = DemoUI.Hex(0x6ECDA5);
        private static readonly Color tagColor = DemoUI.Hex(0xE6E9F0);
        private static readonly Color wrongColor = DemoUI.Hex(0xE0533D);

        private readonly List<IBaseItem> items = new List<IBaseItem>();
        private readonly List<Transform> parts = new List<Transform>();
        private readonly List<Transform> tags = new List<Transform>();
        private Transform inspector, eye;
        private bool busy;

        protected override void Build(DemoMode mode)
        {
            items.Clear();
            parts.Clear();
            tags.Clear();
            busy = false;
            items.Add(new Crate());
            items.Add(new Turret());
            items.Add(new ArmoredTurret());

            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.25f, 0f), new Vector3(11.6f, 0.3f, 7f), floorColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, 0.9f, 3.4f), new Vector3(11.6f, 2.4f, 0.3f), wallColor);
            for (int i = -5; i <= 5; i++)
                Stage.Add(PrimitiveType.Cube, new Vector3(i * 1.1f, 2.3f, 3.4f), new Vector3(0.55f, 0.4f, 0.3f), wallColor);
            inspector = Stage.Add(PrimitiveType.Sphere, new Vector3(-5f, 3f, 0f), Vector3.one * 0.65f, inspectorColor, "inspector");
            eye = Stage.Add(PrimitiveType.Sphere, new Vector3(-5f, 3f, -0.32f), Vector3.one * 0.22f, barrelColor);
            ShowItems();
            Stage.Frame(new Vector3(0f, 0.6f, -0.2f), 8.4f);
            Metric("repair bill/real", "-");
            Metric("blast damage", "-");
        }

        protected override void DrawControls()
        {
            Button("Repair bill", Repair, !busy);
            Button("Blast report", Blast, !busy);
            Button("Add item", AddItem, !busy && items.Count < MaxItems);
        }

        protected override void Showcase() => Repair();

        private void Repair()
        {
            var bill = new RepairBill();
            var naive = new NaiveRepairBill();
            // The honest price, to compare the chain of ifs against
            var real = new RepairBill();
            Inspect(i =>
            {
                items[i].Accept(real);
                if (Mode == DemoMode.With)
                {
                    Flash(items[i]);
                    Flash(bill);
                    items[i].Accept(bill);
                    Tag(i, bill.Lines[bill.Lines.Count - 1], false);
                }
                else
                {
                    Flash(naive);
                    Flash(items[i]);
                    int cost = naive.Add(items[i]);
                    bool wrong = naive.Total != real.Total && items[i] is ArmoredTurret;
                    Tag(i, items[i].GetType().Name + ": " + cost, wrong);
                }
                int total = Mode == DemoMode.With ? bill.Total : naive.Total;
                Metric("repair bill/real", total + " / " + real.Total, total != real.Total);
            });
        }

        private void Blast()
        {
            var report = new BlastReport();
            var naive = new NaiveBlastReport();
            var real = new BlastReport();
            Inspect(i =>
            {
                items[i].Accept(real);
                if (Mode == DemoMode.With)
                {
                    Flash(items[i]);
                    Flash(report);
                    items[i].Accept(report);
                    Tag(i, report.Lines[report.Lines.Count - 1], false);
                }
                else
                {
                    Flash(naive);
                    Flash(items[i]);
                    int damage = naive.Add(items[i]);
                    bool wrong = naive.Total != real.Total && items[i] is ArmoredTurret;
                    Tag(i, items[i].GetType().Name + ": " + damage + " damage", wrong);
                }
                int total = Mode == DemoMode.With ? report.Total : naive.Total;
                Metric("blast damage", total.ToString(), total != real.Total);
            });
        }

        /// <summary>Flies to each item in turn and visits it on arrival.</summary>
        private void Inspect(System.Action<int> visit)
        {
            busy = true;
            foreach (Transform tag in tags) Stage.Remove(tag);
            tags.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                int index = i;
                Stage.After(StepSeconds * i, () =>
                {
                    var at = new Vector3(X(index), 3f, 0f);
                    Stage.Move(inspector, at, StepSeconds * 0.6f);
                    Stage.Move(eye, at + Vector3.back * 0.32f, StepSeconds * 0.6f);
                });
                Stage.After(StepSeconds * (i + 0.7f), () =>
                {
                    visit(index);
                    if (index == items.Count - 1) busy = false;
                });
            }
        }

        private void Tag(int index, string line, bool wrong)
        {
            // Alternate depth so that neighbouring labels do not collide
            var at = new Vector3(X(index), 0.15f, index % 2 == 0 ? -1.6f : -2.7f);
            Transform tag = Stage.Add(PrimitiveType.Cube, at, new Vector3(1.3f, 0.2f, 0.6f), wrong ? wrongColor : tagColor,
                line.Substring(line.IndexOf(':') + 2) + (wrong ? " (wrong)" : ""));
            Stage.Punch(tag);
            tags.Add(tag);
            Log(line, wrong ? LogKind.Bad : LogKind.Info);
        }

        private void AddItem()
        {
            int kind = items.Count % 3;
            items.Add(kind == 0 ? new Crate() : kind == 1 ? new Turret() : (IBaseItem)new ArmoredTurret());
            foreach (Transform tag in tags) Stage.Remove(tag);
            tags.Clear();
            ShowItems();
            Log("Added a " + items[items.Count - 1].GetType().Name);
        }

        private float X(int index) => (index - (items.Count - 1) * 0.5f) * Spacing;

        private void ShowItems()
        {
            foreach (Transform part in parts) Stage.Remove(part);
            parts.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                float x = X(i);
                Part(PrimitiveType.Cylinder, x, 0f, 0f, new Vector3(1.6f, 0.08f, 1.6f), padColor);
                if (items[i] is Crate)
                {
                    Part(PrimitiveType.Cube, x, 0.55f, 0f, new Vector3(1f, 0.95f, 1f), woodColor, "crate");
                    Part(PrimitiveType.Cube, x, 0.55f, 0f, new Vector3(1.06f, 0.18f, 1.06f), bandColor);
                    continue;
                }
                bool armored = items[i] is ArmoredTurret;
                Part(PrimitiveType.Cylinder, x, 0.45f, 0f, new Vector3(0.75f, 0.38f, 0.75f), gunColor);
                Part(PrimitiveType.Sphere, x, 1.1f, 0f, Vector3.one * 0.85f, gunColor, armored ? "armoured" : "turret");
                Part(PrimitiveType.Cube, x, 1.1f, -0.6f, new Vector3(0.22f, 0.22f, 0.8f), barrelColor);
                if (!armored) continue;
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Cube, x + side * 0.55f, 0.75f, 0f, new Vector3(0.2f, 1.1f, 0.9f), armorColor);
                Part(PrimitiveType.Cube, x, 0.55f, -0.5f, new Vector3(0.9f, 0.6f, 0.18f), armorColor);
            }
        }

        private void Part(PrimitiveType type, float x, float y, float z, Vector3 size, Color color, string label = "")
        {
            parts.Add(Stage.Add(type, new Vector3(x, y, z), size, color, label));
        }
    }
}
