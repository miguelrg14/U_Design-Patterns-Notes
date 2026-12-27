using UnityEngine;

namespace DesignPatterns.D23_Observer
{
    /// <summary>A health bar, the music and a trophy react to the boss.</summary>
    public sealed partial class ObserverDemo : DemoBase
    {
        private const float PollSeconds = 0.5f;
        private const int DipHealth = 20;

        private static readonly Color floorColor = DemoUI.Hex(0x343A4E);
        private static readonly Color padColor = DemoUI.Hex(0x4A5270);
        private static readonly Color wallColor = DemoUI.Hex(0x262A39);
        private static readonly Color bossColor = DemoUI.Hex(0x8E3B46);
        private static readonly Color hornColor = DemoUI.Hex(0xE8D8B0);
        private static readonly Color healthColor = DemoUI.Hex(0x5CC27A);
        private static readonly Color lowColor = DemoUI.Hex(0xE0533D);
        private static readonly Color lineColor = DemoUI.Hex(0x7C87B0);
        private static readonly Color offColor = DemoUI.Hex(0x3F4357);
        private static readonly Color goldColor = DemoUI.Hex(0xF2C14E);
        private static readonly Color pulseColor = DemoUI.Hex(0x6ECDA5);
        private static readonly Color askColor = DemoUI.Hex(0xAAB0C0);
        private static readonly Color darkColor = DemoUI.Hex(0x1C1F2B);

        private static readonly Vector3 source = new Vector3(0f, 0.3f, 1f);

        private readonly bool[] on = { true, true, true };
        private readonly Transform[] lines = new Transform[3];
        private readonly Transform[] notes = new Transform[4];
        private Boss boss;
        private HealthBar bar;
        private MusicDirector music;
        private TrophyTracker trophy;
        private NaiveHealthBar naiveBar;
        private NaiveMusicDirector naiveMusic;
        private NaiveTrophyTracker naiveTrophy;
        private Transform bossHead, bossBar, barFill, speaker, cup, cupBase;
        private int reads, changes;
        private float sincePoll, shownDelay;
        private bool dipped;

        protected override void Build(DemoMode mode)
        {
            boss = new Boss();
            bar = null;
            music = null;
            trophy = null;
            naiveBar = null;
            naiveMusic = null;
            naiveTrophy = null;
            reads = 0;
            changes = 0;
            sincePoll = 0f;
            shownDelay = 0f;
            dipped = false;
            for (int i = 0; i < 3; i++) on[i] = true;
            if (mode == DemoMode.With)
            {
                bar = new HealthBar();
                music = new MusicDirector();
                trophy = new TrophyTracker();
                bar.Follow(boss);
                music.Follow(boss);
                trophy.Follow(boss);
            }
            else
            {
                naiveBar = new NaiveHealthBar();
                naiveMusic = new NaiveMusicDirector();
                naiveTrophy = new NaiveTrophyTracker();
            }
            boss.HealthChanged += OnBossChanged;

            BuildScene();
            ShowBoss(boss.Health);
            ShowListeners(bar != null ? bar.Shown : naiveBar.Shown);
            Stage.Frame(new Vector3(0f, 0.8f, 0f), 8.4f);
            Metric("trophy", "-");
            ShowReads();
        }

        protected override void Tick(float dt)
        {
            if (Mode == DemoMode.With) return;
            sincePoll += dt;
            if (sincePoll < PollSeconds) return;
            sincePoll -= PollSeconds;
            Poll();
        }

        protected override void DrawControls()
        {
            Button("Hit 10", Hit);
            Button("Hit and heal", HitAndHeal, boss.Health > DipHealth);
            string verb = Mode == DemoMode.With ? " subscribed" : " polling";
            Toggle("Health bar" + verb, on[0], value => Subscribe(0, value));
            Toggle("Music" + verb, on[1], value => Subscribe(1, value));
            Toggle("Trophy" + verb, on[2], value => Subscribe(2, value));
        }

        protected override void Showcase()
        {
            Hit();
            Stage.After(0.4f, Hit);
            Stage.After(0.8f, Hit);
            Stage.After(1.4f, HitAndHeal);
        }

        private void Hit()
        {
            boss.Hit(10);
            Log("Boss hit: " + boss.Health);
        }

        private void HitAndHeal()
        {
            int amount = boss.Health - DipHealth;
            if (amount <= 0) return;
            boss.Hit(amount);
            boss.Heal(amount);
            Log("Boss fell to " + DipHealth + " and healed back to " + boss.Health);
        }

        private void OnBossChanged(HealthChange change)
        {
            changes++;
            dipped |= change.Current <= TrophyTracker.Threshold;
            Flash(boss);
            // Changes made in the same frame are shown one after another
            float delay = shownDelay;
            shownDelay += 0.35f;
            Stage.After(delay, () => React(change.Current));
            ShowReads();
        }

        private void React(int health)
        {
            shownDelay = Mathf.Max(0f, shownDelay - 0.35f);
            ShowBoss(health);
            Stage.Punch(bossHead);
            if (Mode != DemoMode.With) return;

            for (int i = 0; i < 3; i++)
            {
                if (!on[i]) continue;
                reads++;
                Pulse(source, Listener(i), pulseColor);
                Flash(i == 0 ? (object)bar : i == 1 ? (object)music : trophy);
            }
            // The bar shows each value it was told, in order
            ShowListeners(on[0] ? health : bar.Shown);
            ShowReads();
            ShowTrophy();
        }

        private void Poll()
        {
            if (on[0]) { naiveBar.Poll(boss); Flash(naiveBar); }
            if (on[1]) { naiveMusic.Poll(boss); Flash(naiveMusic); }
            if (on[2]) { naiveTrophy.Poll(boss); Flash(naiveTrophy); }
            for (int i = 0; i < 3; i++)
            {
                if (!on[i]) continue;
                reads++;
                Pulse(Listener(i), source, askColor);
            }
            ShowListeners(naiveBar.Shown);
            ShowReads();
            ShowTrophy();
        }

        private void Subscribe(int index, bool value)
        {
            on[index] = value;
            if (Mode == DemoMode.With)
            {
                if (index == 0) { if (value) bar.Follow(boss); else bar.Unfollow(boss); }
                else if (index == 1) { if (value) music.Follow(boss); else music.Unfollow(boss); }
                else if (value) trophy.Follow(boss);
                else trophy.Unfollow(boss);
                ShowListeners(bar.Shown);
                ShowTrophy();
            }
            Stage.Tint(lines[index], value ? lineColor : offColor);
            Log((index == 0 ? "Health bar " : index == 1 ? "Music " : "Trophy ") + (value ? "listens again" : "stopped listening"));
        }

        private void Pulse(Vector3 from, Vector3 to, Color color)
        {
            Transform pulse = Stage.Add(PrimitiveType.Sphere, from, Vector3.one * 0.28f, color);
            Stage.Move(pulse, to, 0.3f, () => Stage.Remove(pulse));
        }

        private void ShowReads()
        {
            Metric("reads / changes", reads + " / " + changes, Mode == DemoMode.Without);
        }

        private void ShowTrophy()
        {
            bool earned = Mode == DemoMode.With ? trophy.Earned : naiveTrophy.Earned;
            string value = earned ? "given" : dipped ? "missed" : "-";
            Metric("trophy", value, value == "missed");
            Stage.Tint(cup, earned ? goldColor : offColor);
            Stage.Tint(cupBase, earned ? goldColor : offColor);
            Stage.SetLabel(cup, earned ? "trophy given" : "no trophy");
        }

        private void ShowBoss(int health)
        {
            SetWidth(bossBar, -1.5f, 3f * health / Boss.MaxHealth);
            Stage.Tint(bossBar, health <= TrophyTracker.Threshold ? lowColor : healthColor);
            Stage.SetLabel(bossBar, "boss " + health);
        }

        private void ShowListeners(int barValue)
        {
            SetWidth(barFill, -4.9f, 2.2f * barValue / Boss.MaxHealth);
            Stage.SetLabel(barFill, "health bar " + barValue);

            string track = Mode == DemoMode.With ? music.Track : naiveMusic.Track;
            Stage.SetLabel(speaker, "music: " + track);
            int loud = track == "calm" ? 1 : track == "battle" ? 2 : 3;
            for (int i = 0; i < notes.Length; i++)
            {
                float height = 0.15f + 0.22f * loud * (1 + i % 2);
                notes[i].localScale = new Vector3(0.18f, height, 0.18f);
                notes[i].position = new Vector3(-0.45f + 0.3f * i, height * 0.5f, -3.2f);
            }
        }

        private static void SetWidth(Transform item, float left, float width)
        {
            width = Mathf.Max(0.05f, width);
            Vector3 position = item.position;
            item.position = new Vector3(left + width * 0.5f, position.y, position.z);
            item.localScale = new Vector3(width, item.localScale.y, item.localScale.z);
        }

        private static Vector3 Listener(int index) => new Vector3((index - 1) * 3.8f, 0.3f, -2.3f);

        private void BuildScene()
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.2f, 0f), new Vector3(11.6f, 0.2f, 8.4f), floorColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, 0.9f, 4f), new Vector3(11.6f, 2.2f, 0.3f), wallColor);
            Stage.Add(PrimitiveType.Cylinder, new Vector3(0f, -0.05f, 2f), new Vector3(3.4f, 0.08f, 3.4f), padColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, 0.8f, 2f), new Vector3(1.6f, 1.6f, 1.2f), bossColor);
            bossHead = Stage.Add(PrimitiveType.Sphere, new Vector3(0f, 2.05f, 2f), Vector3.one * 1.1f, bossColor);
            for (int side = -1; side <= 1; side += 2)
            {
                Stage.Add(PrimitiveType.Sphere, new Vector3(side * 0.22f, 2.15f, 1.48f), Vector3.one * 0.18f, goldColor);
                Stage.Add(PrimitiveType.Cylinder, new Vector3(side * 0.55f, 2.6f, 2f), new Vector3(0.18f, 0.35f, 0.18f), hornColor);
                Stage.Add(PrimitiveType.Cube, new Vector3(side * 1.1f, 0.9f, 2f), new Vector3(0.4f, 1.2f, 0.5f), bossColor);
            }
            bossBar = Stage.Add(PrimitiveType.Cube, new Vector3(0f, 3.4f, 2f), new Vector3(3f, 0.25f, 0.25f), healthColor);

            for (int i = 0; i < 3; i++)
            {
                lines[i] = Stage.Line(source, Listener(i), lineColor, 0.07f);
                Stage.Add(PrimitiveType.Cube, Listener(i) + new Vector3(0f, -0.3f, -0.4f), new Vector3(3f, 0.15f, 2f), padColor);
            }

            Stage.Add(PrimitiveType.Cube, new Vector3(-3.8f, 0.6f, -2.7f), new Vector3(2.5f, 1.1f, 0.2f), darkColor);
            barFill = Stage.Add(PrimitiveType.Cube, new Vector3(-3.8f, 0.7f, -2.85f), new Vector3(2.2f, 0.35f, 0.1f), healthColor);

            speaker = Stage.Add(PrimitiveType.Cube, new Vector3(0f, 0.55f, -2.4f), new Vector3(1.2f, 1.1f, 0.8f), darkColor);
            Stage.Add(PrimitiveType.Sphere, new Vector3(0f, 0.55f, -2.85f), new Vector3(0.7f, 0.7f, 0.2f), lineColor);
            for (int i = 0; i < notes.Length; i++)
                notes[i] = Stage.Add(PrimitiveType.Cube, Vector3.zero, Vector3.one * 0.18f, pulseColor);

            Stage.Add(PrimitiveType.Cube, new Vector3(3.8f, 0.25f, -2.5f), new Vector3(1.1f, 0.5f, 1f), darkColor);
            cupBase = Stage.Add(PrimitiveType.Cylinder, new Vector3(3.8f, 0.8f, -2.5f), new Vector3(0.2f, 0.3f, 0.2f), offColor);
            cup = Stage.Add(PrimitiveType.Sphere, new Vector3(3.8f, 1.35f, -2.5f), new Vector3(0.9f, 0.7f, 0.9f), offColor, "no trophy");
        }
    }
}
