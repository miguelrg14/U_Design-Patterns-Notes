using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D36_ServiceLocator
{
    /// <summary>An inn at night: a door, a chest and a bell make sounds while a guest sleeps.</summary>
    public sealed partial class ServiceLocatorDemo : DemoBase
    {
        private const int Door = 0, Chest = 1, Bell = 2;
        private const float UseSeconds = 1.6f, RingSeconds = 1.2f;
        private const int RingDots = 24;

        private sealed class Ring
        {
            public readonly Transform[] Dots = new Transform[RingDots];
            public Vector3 Centre;
            public float Age;
        }

        private static readonly Color floorColor = DemoUI.Hex(0x3A2E28);
        private static readonly Color wallColor = DemoUI.Hex(0x2B2F45);
        private static readonly Color woodColor = DemoUI.Hex(0x8A5A34);
        private static readonly Color darkWoodColor = DemoUI.Hex(0x4E3424);
        private static readonly Color holeColor = DemoUI.Hex(0x12131C);
        private static readonly Color goldColor = DemoUI.Hex(0xE7B84B);
        private static readonly Color speakerColor = DemoUI.Hex(0x6ECDA5);
        private static readonly Color offColor = DemoUI.Hex(0x565A6B);
        private static readonly Color wireColor = DemoUI.Hex(0x6B7499);
        private static readonly Color soundColor = DemoUI.Hex(0x8FE3FF);
        private static readonly Color wakeColor = DemoUI.Hex(0xFF6B4A);
        private static readonly Color blanketColor = DemoUI.Hex(0x47639E);
        private static readonly Color skinColor = DemoUI.Hex(0xE5B891);
        private static readonly Color moonColor = DemoUI.Hex(0xE9E4C4);

        private static readonly Vector3[] sources =
            { new Vector3(-3.3f, 0.9f, 1.8f), new Vector3(-1.1f, 0.6f, 0.2f), new Vector3(1.2f, 1.1f, 0.6f) };

        private readonly Transform[] speakers = new Transform[3];
        private readonly float[] since = new float[3];
        private readonly List<Ring> rings = new List<Ring>();
        private readonly List<string> requests = new List<string>();
        private Door door;
        private Chest chest;
        private Bell bell;
        private NaiveDoor naiveDoor;
        private NaiveChest naiveChest;
        private NaiveBell naiveBell;
        private SpeakerSound speaker;
        private Transform doorPanel, chestLid, bellBody, clapper, guest, lantern;
        private bool quiet, logging, awake;
        private int disturbances;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetServices() => Services.Reset();

        protected override void Build(DemoMode mode)
        {
            bool with = mode == DemoMode.With;
            Services.Reset();
            rings.Clear();
            requests.Clear();
            quiet = logging = awake = false;
            disturbances = 0;
            for (int i = 0; i < 3; i++) since[i] = UseSeconds;
            door = with ? new Door() : null;
            chest = with ? new Chest() : null;
            bell = with ? new Bell() : null;
            naiveDoor = with ? null : new NaiveDoor();
            naiveChest = with ? null : new NaiveChest();
            naiveBell = with ? null : new NaiveBell();
            speaker = with ? new SpeakerSound() : null;
            if (with) Services.Provide(speaker);

            BuildScene(with);
            Pose();
            Stage.Frame(new Vector3(0f, 1f, 0.1f), 7.6f);
            Show();
        }

        protected override void Tick(float dt)
        {
            for (int i = 0; i < 3; i++) since[i] = Mathf.Min(UseSeconds, since[i] + dt);
            Pose();
            for (int r = rings.Count - 1; r >= 0; r--)
            {
                Ring ring = rings[r];
                ring.Age += dt;
                if (ring.Age < RingSeconds)
                {
                    Spread(ring);
                    continue;
                }
                foreach (Transform dot in ring.Dots) Stage.Remove(dot);
                rings.RemoveAt(r);
            }
        }

        protected override void DrawControls()
        {
            Button("Door", () => Use(Door));
            Button("Chest", () => Use(Chest));
            Button("Bell", () => Use(Bell));
            Button("All", UseAll);
            Toggle("Quiet hours", quiet, SetQuiet);
            if (Mode == DemoMode.With) Toggle("Log requests", logging, SetLogging);
        }

        protected override void Showcase()
        {
            Stage.After(0.5f, () => SetQuiet(true));
            Stage.After(2.4f, UseAll);
        }

        private void UseAll()
        {
            for (int i = 0; i < 3; i++) Use(i);
        }

        private void Use(int prop)
        {
            SpeakerSound output = Mode == DemoMode.With ? speaker
                : prop == Door ? naiveDoor.Speaker : prop == Chest ? naiveChest.Speaker : naiveBell.Speaker;
            int before = output.Played.Count;
            if (Mode == DemoMode.With)
            {
                if (prop == Door) { door.Open(); Flash(door); }
                else if (prop == Chest) { chest.Open(); Flash(chest); }
                else { bell.Ring(); Flash(bell); }
                Flash(nameof(Services));
                Flash(nameof(ISoundService));
                if (logging) Flash(nameof(LoggedSound));
                Flash(quiet ? nameof(SilentSound) : nameof(SpeakerSound));
            }
            else
            {
                if (prop == Door) { naiveDoor.Open(); Flash(naiveDoor); }
                else if (prop == Chest) { naiveChest.Open(); Flash(naiveChest); }
                else { naiveBell.Ring(); Flash(naiveBell); }
                Flash(output);
            }
            since[prop] = 0f;

            string name = prop == Door ? "door" : prop == Chest ? "chest" : "bell";
            if (output.Played.Count == before) Log(name + ": no sound", LogKind.Good);
            else
            {
                AddRing(sources[prop]);
                if (quiet)
                {
                    disturbances++;
                    awake = true;
                    Log(name + " is heard: the guest wakes up", LogKind.Bad);
                }
                else Log(name + " is heard");
            }
            Show();
        }

        private void SetQuiet(bool value)
        {
            quiet = value;
            if (quiet) awake = false;
            if (Mode == DemoMode.With)
            {
                Provide();
                Log(quiet ? "Quiet hours: a silent service is provided" : "The speaker is provided again");
            }
            else
            {
                // The menu was only ever given the speaker of the bell
                naiveBell.Speaker.Muted = quiet;
                Flash(nameof(NaiveBell));
                Log(quiet ? "Quiet hours: the menu mutes the one speaker it knows" : "The bell speaker is on again");
            }
            Show();
        }

        private void SetLogging(bool value)
        {
            logging = value;
            Provide();
            Log(logging ? "The service is now wrapped in a log" : "Log removed");
            Show();
        }

        private void Provide()
        {
            ISoundService service = quiet ? new SilentSound() : (ISoundService)speaker;
            Services.Provide(logging ? new LoggedSound(service, requests) : service);
            Flash(nameof(Services));
        }

        private void Show()
        {
            Metric("heard in quiet hours", disturbances.ToString(), disturbances > 0);
            Metric("speakers created", Mode == DemoMode.With ? "1" : new HashSet<SpeakerSound>
                { naiveDoor.Speaker, naiveChest.Speaker, naiveBell.Speaker }.Count.ToString(), Mode == DemoMode.Without);
            if (Mode == DemoMode.With)
            {
                Metric("requests logged", requests.Count.ToString());
                Stage.Tint(speakers[0], quiet ? offColor : speakerColor);
                Stage.SetLabel(speakers[0], (quiet ? "silent" : "one speaker") + (logging ? " + log" : ""));
            }
            else
            {
                bool muted = naiveBell.Speaker.Muted;
                Stage.Tint(speakers[Bell], muted ? offColor : speakerColor);
                Stage.SetLabel(speakers[Bell], muted ? "muted" : "speaker");
            }
            Stage.Tint(guest, awake ? wakeColor : skinColor);
            Stage.SetLabel(guest, awake ? "awake!" : "Zzz");
            Stage.Tint(lantern, quiet ? moonColor : goldColor);
            Stage.SetLabel(lantern, quiet ? "quiet hours" : "open hours");
        }

        private void AddRing(Vector3 centre)
        {
            var ring = new Ring { Centre = centre };
            for (int i = 0; i < RingDots; i++)
                ring.Dots[i] = Stage.Add(PrimitiveType.Sphere, centre, Vector3.one * 0.1f, soundColor);
            Spread(ring);
            rings.Add(ring);
        }

        private static void Spread(Ring ring)
        {
            float radius = 0.4f + 1.3f * ring.Age / RingSeconds;
            for (int i = 0; i < RingDots; i++)
            {
                float angle = i * Mathf.PI * 2f / RingDots;
                ring.Dots[i].position = ring.Centre + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
            }
        }

        // Each prop opens or swings once and comes back to rest
        private void Pose()
        {
            float open = Mathf.Sin(Mathf.PI * since[Door] / UseSeconds);
            Quaternion turn = Quaternion.Euler(0f, 70f * open, 0f);
            doorPanel.SetPositionAndRotation(new Vector3(-3.85f, 0.9f, 2.2f) + turn * new Vector3(0.55f, 0f, 0f), turn);

            open = Mathf.Sin(Mathf.PI * since[Chest] / UseSeconds);
            turn = Quaternion.Euler(75f * open, 0f, 0f);
            chestLid.SetPositionAndRotation(new Vector3(-1.1f, 0.7f, 0.6f) + turn * new Vector3(0f, 0.08f, -0.4f), turn);

            float swing = Mathf.Sin(since[Bell] * 12f) * (1f - since[Bell] / UseSeconds);
            turn = Quaternion.Euler(0f, 0f, 35f * swing);
            var hook = new Vector3(1.2f, 1.75f, 0.6f);
            bellBody.SetPositionAndRotation(hook + turn * new Vector3(0f, -0.45f, 0f), turn);
            clapper.position = hook + turn * new Vector3(0f, -0.85f, 0f);
        }

        private void BuildScene(bool with)
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.15f, -0.2f), new Vector3(9.4f, 0.3f, 5.2f), floorColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, 1.3f, 2.45f), new Vector3(9.4f, 2.6f, 0.2f), wallColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(-3.3f, 0.95f, 2.34f), new Vector3(1.15f, 1.9f, 0.05f), holeColor);
            doorPanel = Stage.Add(PrimitiveType.Cube, Vector3.zero, new Vector3(1.1f, 1.8f, 0.12f), woodColor);

            Stage.Add(PrimitiveType.Cube, new Vector3(-1.1f, 0.35f, 0.2f), new Vector3(1.3f, 0.7f, 0.8f), darkWoodColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(-1.1f, 0.4f, -0.22f), new Vector3(0.22f, 0.25f, 0.06f), goldColor);
            chestLid = Stage.Add(PrimitiveType.Cube, Vector3.zero, new Vector3(1.35f, 0.18f, 0.82f), woodColor);

            Stage.Add(PrimitiveType.Cube, new Vector3(0.5f, 0.9f, 0.6f), new Vector3(0.14f, 1.8f, 0.14f), darkWoodColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(1f, 1.8f, 0.6f), new Vector3(1.15f, 0.12f, 0.12f), darkWoodColor);
            bellBody = Stage.Add(PrimitiveType.Capsule, Vector3.zero, new Vector3(0.6f, 0.35f, 0.6f), goldColor);
            clapper = Stage.Add(PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.2f, darkWoodColor);

            Stage.Add(PrimitiveType.Cube, new Vector3(3.2f, 0.25f, -1.2f), new Vector3(2.3f, 0.5f, 1.4f), darkWoodColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(4.4f, 0.6f, -1.2f), new Vector3(0.15f, 1.2f, 1.4f), woodColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(2.9f, 0.62f, -1.2f), new Vector3(1.7f, 0.3f, 1.3f), blanketColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(3.95f, 0.6f, -1.2f), new Vector3(0.6f, 0.18f, 1f), moonColor);
            guest = Stage.Add(PrimitiveType.Sphere, new Vector3(3.9f, 0.95f, -1.2f), Vector3.one * 0.6f, skinColor);

            lantern = Stage.Add(PrimitiveType.Sphere, new Vector3(3.2f, 1.7f, 2.2f), Vector3.one * 0.55f, goldColor);

            if (with)
            {
                var at = new Vector3(-0.6f, 2.35f, 2.2f);
                foreach (Vector3 source in sources) Stage.Line(source, at, wireColor, 0.04f);
                speakers[0] = Stage.Add(PrimitiveType.Cube, at, new Vector3(0.7f, 0.55f, 0.3f), speakerColor);
            }
            else
            {
                float[] x = { -3.3f, -1.1f, 1.2f };
                for (int i = 0; i < 3; i++)
                {
                    var at = new Vector3(x[i], 2.3f, 2.2f);
                    Stage.Line(sources[i], at, wireColor, 0.04f);
                    speakers[i] = Stage.Add(PrimitiveType.Cube, at, new Vector3(0.6f, 0.45f, 0.3f), speakerColor, "speaker");
                }
            }
        }
    }
}
