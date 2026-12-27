using UnityEngine;

namespace DesignPatterns.D22_Memento
{
    /// <summary>A hero saves before the boss, fights and loads the checkpoint again.</summary>
    public sealed partial class MementoDemo : DemoBase
    {
        private const float FirstX = -3.8f, StepX = 1.7f;
        private const float BarLeft = -3.5f, BarLength = 7f;

        private static readonly string[] slotNames = { "Slot 1", "Slot 2", "Slot 3" };
        private static readonly Color floorColor = DemoUI.Hex(0x3A3F52);
        private static readonly Color tileColor = DemoUI.Hex(0x565D75);
        private static readonly Color wallColor = DemoUI.Hex(0x272B3A);
        private static readonly Color heroColor = DemoUI.Hex(0x4C8FD6);
        private static readonly Color skinColor = DemoUI.Hex(0xE8C39E);
        private static readonly Color bossColor = DemoUI.Hex(0x8E3B46);
        private static readonly Color healthColor = DemoUI.Hex(0xD9534F);
        private static readonly Color staminaColor = DemoUI.Hex(0xD9C24F);
        private static readonly Color stoneColor = DemoUI.Hex(0x9AA0AE);
        private static readonly Color flameColor = DemoUI.Hex(0xF2A33A);

        private readonly Transform[] stones = new Transform[CheckpointKeeper.Slots];
        // Health, position and stamina seen at each save, to compare after a restore
        private readonly Vector3Int[] seen = new Vector3Int[CheckpointKeeper.Slots];
        private Hero hero;
        private CheckpointKeeper keeper;
        private NaiveHero naiveHero;
        private NaiveCheckpoint naiveCheckpoint;
        private Transform body, head, sword, healthBar, staminaBar, healthMark, staminaMark;
        private int slot, lastSaved;

        private int Health => Mode == DemoMode.With ? hero.Health : naiveHero.Health;
        private int Position => Mode == DemoMode.With ? hero.Position : naiveHero.Position;
        private int Stamina => Mode == DemoMode.With ? hero.Stamina : naiveHero.Stamina;

        protected override void Build(DemoMode mode)
        {
            hero = null;
            keeper = null;
            naiveHero = null;
            naiveCheckpoint = null;
            if (mode == DemoMode.With)
            {
                hero = new Hero();
                keeper = new CheckpointKeeper();
                hero.Changed += Refresh;
            }
            else
            {
                naiveHero = new NaiveHero();
                naiveCheckpoint = new NaiveCheckpoint();
            }
            lastSaved = 0;
            for (int i = 0; i < stones.Length; i++) stones[i] = null;

            BuildRoom();
            body = Stage.Add(PrimitiveType.Capsule, At(0, 0.65f), new Vector3(0.7f, 0.55f, 0.7f), heroColor);
            head = Stage.Add(PrimitiveType.Sphere, At(0, 1.45f), Vector3.one * 0.55f, skinColor, "hero");
            sword = Stage.Add(PrimitiveType.Cube, At(0, 0.9f) + Vector3.right * 0.5f, new Vector3(0.12f, 1f, 0.12f), stoneColor);
            healthBar = Stage.Add(PrimitiveType.Cube, Vector3.zero, Vector3.one, healthColor);
            staminaBar = Stage.Add(PrimitiveType.Cube, Vector3.zero, Vector3.one, staminaColor);
            healthMark = Stage.Add(PrimitiveType.Cube, new Vector3(0f, -2f, 0f), new Vector3(0.08f, 0.6f, 0.6f), Color.white);
            staminaMark = Stage.Add(PrimitiveType.Cube, new Vector3(0f, -2f, 0f), new Vector3(0.08f, 0.6f, 0.6f), Color.white);
            Stage.Frame(new Vector3(0f, 0.4f, -0.4f), 8.4f);
            Refresh();
            Metric("restored = saved", "-");
            Metric("stamina saved/now", "-");
        }

        protected override void DrawControls()
        {
            Choice("Checkpoint", slot, slotNames, value => slot = value);
            Button("Save", Save);
            Button("Fight", Fight);
            Button("Restore last", RestoreLast);
            Button("Restore slot", () => Restore(slot, false));
        }

        protected override void Showcase()
        {
            Save();
            Stage.After(0.5f, Fight);
            Stage.After(1.1f, Fight);
            Stage.After(2f, RestoreLast);
        }

        private void Save()
        {
            if (Mode == DemoMode.With)
            {
                Flash(keeper);
                Flash(hero);
                keeper.Save(hero, slot);
                Flash(nameof(IHeroMemento));
            }
            else
            {
                Flash(naiveCheckpoint);
                Flash(naiveHero);
                naiveCheckpoint.Save(naiveHero, slot);
            }
            seen[slot] = new Vector3Int(Health, Position, Stamina);
            lastSaved = slot;

            Vector3 at = At(Position, 0.2f) + new Vector3((slot - 1) * 0.55f, 0f, -1.1f);
            if (stones[slot] == null) stones[slot] = Stage.Add(PrimitiveType.Cube, at, Vector3.one * 0.4f, stoneColor, (slot + 1).ToString());
            else stones[slot].position = at;
            Stage.Punch(stones[slot]);
            Refresh();
            Log("Saved in slot " + (slot + 1) + ": health " + Health + ", stamina " + Stamina);
        }

        private void Fight()
        {
            if (Mode == DemoMode.With) { Flash(hero); hero.Fight(); }
            else { Flash(naiveHero); naiveHero.Fight(); Refresh(); }
            Stage.Punch(sword);
            Log("Fight: health " + Health + ", stamina " + Stamina);
        }

        private void RestoreLast() => Restore(lastSaved, true);

        private void Restore(int from, bool last)
        {
            bool done;
            if (Mode == DemoMode.With)
            {
                Flash(keeper);
                done = last ? keeper.RestoreLast(hero) : keeper.Restore(hero, from);
                if (done) Flash(hero);
            }
            else
            {
                Flash(naiveCheckpoint);
                done = last ? naiveCheckpoint.RestoreLast(naiveHero) : naiveCheckpoint.Restore(naiveHero, from);
                if (done) Flash(naiveHero);
                Refresh();
            }
            if (!done)
            {
                Log("Nothing saved there yet");
                return;
            }

            bool same = seen[from] == new Vector3Int(Health, Position, Stamina);
            Metric("restored = saved", same ? "yes" : "no", !same);
            Metric("stamina saved/now", seen[from].z + " / " + Stamina, seen[from].z != Stamina);
            Stage.Punch(head);
            Log(same ? "Restored slot " + (from + 1) + " exactly"
                : "Restored health " + Health + " with stamina " + Stamina + ": a state that never existed",
                same ? LogKind.Good : LogKind.Bad);
        }

        private void Refresh()
        {
            Stage.Move(body, At(Position, 0.65f), 0.25f);
            Stage.Move(head, At(Position, 1.45f), 0.25f);
            Stage.Move(sword, At(Position, 0.9f) + Vector3.right * 0.5f, 0.25f);
            SetBar(healthBar, healthMark, Health, seen[lastSaved].x, -2.6f, "health ");
            SetBar(staminaBar, staminaMark, Stamina, seen[lastSaved].z, -3.7f, "stamina ");
        }

        private void SetBar(Transform bar, Transform mark, int value, int saved, float z, string name)
        {
            float length = Mathf.Max(0.05f, BarLength * value / 100f);
            bar.position = new Vector3(BarLeft + length * 0.5f, 0.2f, z);
            bar.localScale = new Vector3(length, 0.3f, 0.45f);
            Stage.SetLabel(bar, name + value);
            // The white mark is the value that was saved
            bool any = stones[lastSaved] != null;
            mark.position = new Vector3(BarLeft + BarLength * saved / 100f, any ? 0.2f : -2f, z);
        }

        private void BuildRoom()
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.2f, -0.5f), new Vector3(11.6f, 0.2f, 8f), floorColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, 1.1f, 3.4f), new Vector3(11.6f, 2.6f, 0.3f), wallColor);
            for (int i = 0; i <= Hero.LastStep; i++)
                Stage.Add(PrimitiveType.Cube, At(i, -0.08f), new Vector3(1.5f, 0.1f, 1.5f), tileColor);
            for (int i = -1; i <= 1; i++)
            {
                Stage.Add(PrimitiveType.Cylinder, new Vector3(i * 3.6f, 1.1f, 3f), new Vector3(0.4f, 1.2f, 0.4f), tileColor);
                Stage.Add(PrimitiveType.Sphere, new Vector3(i * 3.6f, 2.55f, 3f), Vector3.one * 0.35f, flameColor);
            }
            Stage.Add(PrimitiveType.Cube, new Vector3(4.8f, 0.8f, 0f), new Vector3(1.3f, 1.6f, 1.2f), bossColor);
            Stage.Add(PrimitiveType.Sphere, new Vector3(4.8f, 2.05f, 0f), Vector3.one * 0.95f, bossColor, "boss");
            for (int side = -1; side <= 1; side += 2)
                Stage.Add(PrimitiveType.Cylinder, new Vector3(4.8f + side * 0.45f, 2.55f, 0f), new Vector3(0.15f, 0.3f, 0.15f), skinColor);
        }

        private static Vector3 At(int step, float y) => new Vector3(FirstX + step * StepX, y, 0f);
    }
}
