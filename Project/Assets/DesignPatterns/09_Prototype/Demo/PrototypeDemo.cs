using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D09_Prototype
{
    /// <summary>A hit slime splits into a copy of itself, in its current state.</summary>
    public sealed partial class PrototypeDemo : DemoBase
    {
        private const string Poison = "poison";
        private const int CopiesPerRow = 3;

        private sealed class View
        {
            public object Slime;
            public Vector3 Spot;
            public readonly List<Transform> Parts = new List<Transform>();
        }

        private static readonly string[] kindNames = { "Slime", "Fire slime" };
        private static readonly float[] rows = { 1.1f, -1.8f };
        private static readonly Color floorColor = DemoUI.Hex(0x232938);
        private static readonly Color penColor = DemoUI.Hex(0x333B4F);
        private static readonly Color selectedColor = DemoUI.Hex(0x56648A);
        private static readonly Color slimeColor = DemoUI.Hex(0x4A90D9);
        private static readonly Color fireColor = DemoUI.Hex(0xE8692C);
        private static readonly Color flameColor = DemoUI.Hex(0xFFD24A);
        private static readonly Color poisonColor = DemoUI.Hex(0x7ED321);
        private static readonly Color eyeColor = DemoUI.Hex(0xF4F6FA);
        private static readonly Color pupilColor = DemoUI.Hex(0x10131A);
        private static readonly Color woodColor = DemoUI.Hex(0x6B5440);

        private readonly Transform[] pens = new Transform[2];
        private readonly View[] originals = new View[2];
        private readonly List<View>[] copies = { new List<View>(), new List<View>() };
        private SlimeShelf shelf;
        private NaiveSplitter splitter;
        private NaiveSlime[] templates;
        private View lastCopy;
        private object lastSource;
        private int selected;

        protected override void Build(DemoMode mode)
        {
            lastCopy = null;
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.3f, 0.3f), new Vector3(11f, 0.2f, 7.6f), floorColor);
            for (int i = 0; i < 2; i++)
                pens[i] = Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.15f, rows[i]), new Vector3(10.4f, 0.1f, 2.4f), penColor);

            object green, fire;
            if (mode == DemoMode.With)
            {
                var a = new Slime(3);
                var b = new FireSlime(3, 5);
                shelf = new SlimeShelf();
                shelf.Store(kindNames[0], a);
                shelf.Store(kindNames[1], b);
                green = a;
                fire = b;
            }
            else
            {
                splitter = new NaiveSplitter();
                templates = new[] { new NaiveSlime { Size = 3 }, new NaiveFireSlime { Size = 3, Heat = 5 } };
                green = new NaiveSlime { Size = 3 };
                fire = new NaiveFireSlime { Size = 3, Heat = 5 };
            }

            Stage.Add(PrimitiveType.Cube, new Vector3(0f, 0.3f, 3.5f), new Vector3(5f, 0.2f, 0.9f), woodColor,
                mode == DemoMode.With ? "shelf of prototypes" : "shelf of templates");
            for (int i = 0; i < 2; i++)
            {
                var at = new Vector3(i * 2.4f - 1.2f, 0.75f, 3.5f);
                Stage.Add(PrimitiveType.Sphere, at, new Vector3(0.9f, 0.7f, 0.7f), i == 0 ? slimeColor : fireColor);
                Stage.Add(PrimitiveType.Cylinder, at + Vector3.up * 0.45f, new Vector3(0.45f, 0.08f, 0.45f), woodColor);
            }

            copies[0].Clear();
            copies[1].Clear();
            originals[0] = AddView(green, new Vector3(-3.8f, 0f, rows[0]));
            originals[1] = AddView(fire, new Vector3(-3.8f, 0f, rows[1]));
            Select(selected);
            Refresh();
            Stage.Frame(new Vector3(0f, 0.2f, 0.4f), 8f);
        }

        protected override void DrawControls()
        {
            Choice("Slime", selected, kindNames, Select);
            Button("Split selected", SplitSelected);
            Button("Poison copy", PoisonCopy, lastCopy != null);
            Button("Spawn from shelf", SpawnFromShelf);
        }

        protected override void Showcase()
        {
            Select(0);
            SplitSelected();
            Stage.After(0.5f, () =>
            {
                Select(1);
                SplitSelected();
            });
            Stage.After(1.3f, PoisonCopy);
        }

        private void Select(int kind)
        {
            selected = kind;
            for (int i = 0; i < 2; i++) Stage.Tint(pens[i], i == kind ? selectedColor : penColor);
        }

        private void SplitSelected()
        {
            View original = originals[selected];
            object copy;
            if (Mode == DemoMode.With)
            {
                var slime = (Slime)original.Slime;
                slime.Hit();
                Flash(slime);
                copy = slime.Clone();
            }
            else
            {
                var slime = (NaiveSlime)original.Slime;
                slime.Hit();
                Flash(splitter);
                Flash(slime);
                copy = splitter.Copy(slime);
            }
            lastSource = original.Slime;
            AddCopy(copy, original.Spot);
            bool kept = copy.GetType() == original.Slime.GetType();
            Log(original.Slime.GetType().Name + " split into a " + copy.GetType().Name +
                ", damage " + Damage(copy) + " of " + Damage(original.Slime),
                kept && Damage(copy) == Damage(original.Slime) ? LogKind.Good : LogKind.Bad);
            Metric("type kept", kept ? "yes" : "no", !kept);
            ShowEffects();
        }

        private void SpawnFromShelf()
        {
            object copy;
            if (Mode == DemoMode.With)
            {
                Flash(shelf);
                copy = shelf.Spawn(kindNames[selected]);
            }
            else
            {
                Flash(splitter);
                copy = splitter.Copy(templates[selected]);
            }
            Flash(copy);
            lastSource = Mode == DemoMode.With ? originals[selected].Slime : templates[selected];
            AddCopy(copy, new Vector3(selected * 2.4f - 1.2f, 0f, 3.5f));
            bool kept = copy.GetType() == (Mode == DemoMode.With ? originals[selected].Slime.GetType() : templates[selected].GetType());
            Log("Spawned a " + copy.GetType().Name + " from the shelf", kept ? LogKind.Good : LogKind.Bad);
            Metric("type kept", kept ? "yes" : "no", !kept);
        }

        private void PoisonCopy()
        {
            if (lastCopy == null) return;
            if (lastCopy.Slime is Slime slime) slime.AddEffect(Poison);
            else
            {
                List<string> effects = ((NaiveSlime)lastCopy.Slime).Effects;
                if (!effects.Contains(Poison)) effects.Add(Poison);
            }
            Flash(lastCopy.Slime);
            Refresh();
            ShowEffects();
            int shared = Effects(lastSource);
            Log(shared == 0 ? "Copy poisoned, its source untouched" : "Copy poisoned, and its source too",
                shared == 0 ? LogKind.Good : LogKind.Bad);
        }

        private void ShowEffects()
        {
            if (lastCopy == null) return;
            int count = Effects(lastSource);
            Metric("source effects (want 0)", count.ToString(), count > 0);
        }

        private static int Effects(object slime) => slime is Slime s ? s.Effects.Count : ((NaiveSlime)slime).Effects.Count;

        private static int Size(object slime) => slime is Slime s ? s.Size : ((NaiveSlime)slime).Size;

        private static int Damage(object slime) => slime is Slime s ? s.Damage : ((NaiveSlime)slime).Damage;

        private static bool IsFire(object slime) => slime is FireSlime || slime is NaiveFireSlime;

        private void AddCopy(object slime, Vector3 from)
        {
            List<View> row = copies[selected];
            if (row.Count == CopiesPerRow)
            {
                foreach (Transform part in row[0].Parts) Stage.Remove(part);
                row.RemoveAt(0);
                // The rest shift left to free the last place
                for (int i = 0; i < row.Count; i++) row[i].Spot = CopySpot(selected, i);
            }
            View view = AddView(slime, from);
            view.Spot = CopySpot(selected, row.Count);
            row.Add(view);
            lastCopy = view;
            Refresh();
        }

        private static Vector3 CopySpot(int kind, int index) => new Vector3(-1.2f + index * 2.3f, 0f, rows[kind]);

        private View AddView(object slime, Vector3 spot)
        {
            var view = new View { Slime = slime, Spot = spot };
            view.Parts.Add(Stage.Add(PrimitiveType.Sphere, spot, Vector3.one, slimeColor));
            for (int i = 0; i < 2; i++) view.Parts.Add(Stage.Add(PrimitiveType.Sphere, spot, Vector3.one * 0.26f, eyeColor));
            for (int i = 0; i < 2; i++) view.Parts.Add(Stage.Add(PrimitiveType.Sphere, spot, Vector3.one * 0.12f, pupilColor));
            if (IsFire(slime))
            {
                Transform flame = Stage.Add(PrimitiveType.Cube, spot, Vector3.one * 0.3f, flameColor);
                flame.rotation = Quaternion.Euler(45f, 0f, 45f);
                view.Parts.Add(flame);
            }
            return view;
        }

        private void Refresh()
        {
            for (int kind = 0; kind < 2; kind++)
            {
                Show(originals[kind], "original ");
                foreach (View copy in copies[kind]) Show(copy, "");
            }
        }

        private void Show(View view, string prefix)
        {
            object slime = view.Slime;
            float width = 0.55f + Size(slime) * 0.28f;
            float height = width * 0.75f;
            Transform body = view.Parts[0];
            body.localScale = new Vector3(width, height, width);
            Stage.Tint(body, Effects(slime) > 0 ? poisonColor : IsFire(slime) ? fireColor : slimeColor);
            Stage.SetLabel(body, prefix + "dmg " + Damage(slime));

            Vector3 centre = view.Spot + Vector3.up * (height * 0.5f);
            Stage.Move(body, centre, 0.35f);
            for (int i = 0; i < 2; i++)
            {
                var eye = centre + new Vector3((i * 2 - 1) * width * 0.18f, height * 0.12f, -width * 0.45f);
                Stage.Move(view.Parts[1 + i], eye, 0.35f);
                Stage.Move(view.Parts[3 + i], eye + Vector3.back * 0.12f, 0.35f);
            }
            if (view.Parts.Count > 5) Stage.Move(view.Parts[5], centre + Vector3.up * (height * 0.5f + 0.1f), 0.35f);
        }
    }
}
