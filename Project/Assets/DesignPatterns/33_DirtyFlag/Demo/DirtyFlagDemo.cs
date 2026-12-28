using System;
using UnityEngine;

namespace DesignPatterns.D33_DirtyFlag
{
    /// <summary>One operator move changes five parts of a crane in the same frame.</summary>
    public sealed partial class DirtyFlagDemo : DemoBase
    {
        private const int Changes = 5;
        private const float SwingSeconds = 1.6f;

        private static readonly Color groundColor = DemoUI.Hex(0x3A3F38);
        private static readonly Color railColor = DemoUI.Hex(0x20232B);
        private static readonly Color steelColor = DemoUI.Hex(0x7C87B0);
        private static readonly Color beamColor = DemoUI.Hex(0xB89B4A);
        private static readonly Color cableColor = DemoUI.Hex(0x565D70);
        private static readonly Color woodColor = DemoUI.Hex(0x9A6E45);
        private static readonly Color dirtyColor = DemoUI.Hex(0xFFB020);
        private static readonly Color[] containerColors =
            { DemoUI.Hex(0x4C6070), DemoUI.Hex(0x70504C), DemoUI.Hex(0x55704C) };
        // By recalculations in the last move: one is cool, many are hot
        private static readonly Color[] heatColors =
        {
            DemoUI.Hex(0x5CC27A), DemoUI.Hex(0xD8D35A), DemoUI.Hex(0xEE9A3E),
            DemoUI.Hex(0xEC6A35), DemoUI.Hex(0xE5352B)
        };

        private ICraneNode[] nodes;
        private Transform[] items, beams;
        private int[] before;
        private WorkCounter counter;
        private System.Random random;
        private int workBefore, unread;
        private float sinceSwing;
        private bool auto, slow;

        protected override void Build(DemoMode mode)
        {
            counter = new WorkCounter();
            random = new System.Random(33);
            unread = 0;
            sinceSwing = 0f;
            auto = false;
            slow = false;

            int count = CraneLayout.Parts.Length;
            nodes = new ICraneNode[count];
            items = new Transform[count];
            beams = new Transform[count];
            before = new int[count];
            BuildScene();
            for (int i = 0; i < count; i++)
            {
                (int parent, float x, float y, PartKind kind) = CraneLayout.Parts[i];
                if (mode == DemoMode.With)
                    nodes[i] = new CraneNode(parent < 0 ? null : (CraneNode)nodes[parent], x, y, counter);
                else
                    nodes[i] = new NaiveNode(parent < 0 ? null : (NaiveNode)nodes[parent], x, y, counter);
                if (parent >= 0) beams[i] = Stage.Add(PrimitiveType.Cube, Vector3.zero, Vector3.one, cableColor);
                items[i] = AddPart(kind);
            }
            for (int i = 0; i < count; i++) Place(i);

            Stage.Frame(new Vector3(-0.6f, 3.1f, 0f), 9.6f);
            Metric("changes / recalculations", "0 / 0");
            Metric("wasted recalculations", "0");
        }

        protected override void Tick(float dt)
        {
            if (!auto || unread > 0) return;
            sinceSwing += dt;
            if (sinceSwing >= SwingSeconds) Move();
        }

        protected override void DrawControls()
        {
            Button("Move once", Move, unread == 0);
            Toggle("Auto swing", auto, value => auto = value);
            if (Mode == DemoMode.With) Toggle("Slow motion", slow, value => slow = value);
        }

        protected override void Showcase()
        {
            Stage.After(1.5f, Move);
            Stage.After(4.5f, () =>
            {
                slow = Mode == DemoMode.With;
                Move();
            });
        }

        private void Move()
        {
            if (unread > 0) return;
            sinceSwing = 0f;
            workBefore = counter.Recalculations;
            for (int i = 0; i < nodes.Length; i++)
            {
                before[i] = nodes[i].Recalculations;
                Stage.SetLabel(items[i], "");
                Stage.Tint(items[i], Resting(CraneLayout.Parts[i].Kind));
            }

            Flash(nameof(DirtyFlagDemo));
            Flash(nameof(CraneLayout));
            nodes[CraneLayout.Base].Slide(Between(-4.1f, -3.1f), 0.45f);
            nodes[CraneLayout.Mast].Turn(Between(-3f, 3f));
            nodes[CraneLayout.LowArm].Turn(Between(-5f, 8f));
            nodes[CraneLayout.MiddleArm].Turn(Between(-7f, 7f));
            nodes[CraneLayout.HighArm].Turn(Between(-8f, 8f));
            Flash(nodes[0]);
            Log("Operator move: " + Changes + " changes in one frame");

            if (Mode == DemoMode.Without || !slow)
            {
                for (int i = 0; i < nodes.Length; i++) Read(i);
                Report();
                return;
            }

            // Nothing has been read yet: the parts are still where they were
            unread = nodes.Length;
            for (int i = 0; i < nodes.Length; i++)
            {
                if (((CraneNode)nodes[i]).IsDirty) Stage.Tint(items[i], dirtyColor);
                int index = i;
                Stage.After(1.2f + 0.12f * i, () =>
                {
                    Read(index);
                    Flash(nodes[index]);
                    if (--unread == 0) Report();
                });
            }
            Log("Marked dirty, not worked out yet");
        }

        private float Between(float from, float to) => from + (float)random.NextDouble() * (to - from);

        private void Read(int i)
        {
            Place(i);
            int times = nodes[i].Recalculations - before[i];
            if (times == 0) return;
            Stage.Tint(items[i], heatColors[Math.Min(times, heatColors.Length) - 1]);
            Stage.SetLabel(items[i], "x" + times);
            Stage.Punch(items[i]);
        }

        private void Report()
        {
            int work = counter.Recalculations - workBefore;
            int touched = 0;
            for (int i = 0; i < nodes.Length; i++)
                if (nodes[i].Recalculations > before[i]) touched++;
            Flash(nameof(WorkCounter));
            Flash(nameof(Pose));
            Metric("changes / recalculations", Changes + " / " + work, work > touched);
            Metric("wasted recalculations", (work - touched).ToString(), work > touched);
            Log(work + " recalculations for " + touched + " parts", work > touched ? LogKind.Bad : LogKind.Good);
        }

        private void Place(int i)
        {
            Pose pose = nodes[i].World;
            var position = new Vector3(pose.X, pose.Y, 0f);
            items[i].SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, pose.Degrees));
            int parent = CraneLayout.Parts[i].Parent;
            if (parent < 0) return;

            Vector3 from = items[parent].position;
            PartKind kind = CraneLayout.Parts[i].Kind;
            bool beam = kind == PartKind.Joint || kind == PartKind.Weight;
            // Behind the parts, so their colour stays visible
            var back = new Vector3(0f, 0f, 0.2f);
            Stage.Stretch(beams[i], from + back, position + back, beam ? 0.16f : 0.05f);
            Stage.Tint(beams[i], beam ? beamColor : cableColor);
        }

        private Transform AddPart(PartKind kind)
        {
            PrimitiveType type = kind == PartKind.Joint || kind == PartKind.Hook || kind == PartKind.Wheel
                ? PrimitiveType.Sphere
                : PrimitiveType.Cube;
            Vector3 size = kind switch
            {
                PartKind.Base => new Vector3(1.9f, 0.4f, 0.8f),
                PartKind.Wheel => Vector3.one * 0.45f,
                PartKind.Joint => Vector3.one * 0.34f,
                PartKind.Weight => new Vector3(0.7f, 0.55f, 0.6f),
                PartKind.Cab => new Vector3(0.6f, 0.55f, 0.6f),
                PartKind.Flag => new Vector3(0.6f, 0.32f, 0.08f),
                PartKind.Hook => Vector3.one * 0.26f,
                _ => new Vector3(0.62f, 0.42f, 0.5f)
            };
            return Stage.Add(type, Vector3.zero, size, Resting(kind));
        }

        private static Color Resting(PartKind kind) => kind == PartKind.Crate ? woodColor : steelColor;

        private void BuildScene()
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(-0.6f, -0.2f, 0.4f), new Vector3(12f, 0.2f, 4.6f), groundColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(-3.6f, -0.05f, 0f), new Vector3(4f, 0.1f, 0.5f), railColor);
            // Containers at the back of the yard
            for (int i = 0; i < 5; i++)
                Stage.Add(PrimitiveType.Cube, new Vector3(-0.2f + 1.25f * i, 0.25f, 2f),
                    new Vector3(1.15f, 0.7f, 0.8f), containerColors[i % 3]);
            for (int i = 0; i < 4; i++)
                Stage.Add(PrimitiveType.Capsule, new Vector3(-1.2f + 2f * i, 0.1f, -1.4f),
                    new Vector3(0.2f, 0.25f, 0.2f), heatColors[2]);
        }
    }
}
