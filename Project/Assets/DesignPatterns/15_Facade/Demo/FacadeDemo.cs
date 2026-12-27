using UnityEngine;

namespace DesignPatterns.D15_Facade
{
    /// <summary>A ship with four subsystems that must start in order.</summary>
    public sealed partial class FacadeDemo : DemoBase
    {
        private const string Destination = "Mars";
        private const float StepTime = 0.45f;
        private const float BarHeight = 3f;
        private const float BarX = 4.4f;

        // Same order as the ship, from the stern: engines, navigation, airlock, power
        private static readonly string[] subsystems = { nameof(MainEngines), nameof(Navigation), nameof(Airlock), nameof(PowerGrid) };
        private static readonly string[] moduleNames = { "engines", "navigation", "airlock", "power" };
        private static readonly Color hullColor = DemoUI.Hex(0x7D879E);
        private static readonly Color darkColor = DemoUI.Hex(0x343B4D);
        private static readonly Color litColor = DemoUI.Hex(0x6ECDA5);
        private static readonly Color refusedColor = DemoUI.Hex(0xE0A458);
        private static readonly Color spaceColor = DemoUI.Hex(0x161B2B);
        private static readonly Color flameColor = DemoUI.Hex(0xF2913D);
        private static readonly Color lowColor = DemoUI.Hex(0xE0533D);

        private readonly Transform[] modules = new Transform[4];
        private readonly Transform[] flames = new Transform[2];
        private PowerGrid power;
        private Airlock airlock;
        private Navigation navigation;
        private MainEngines engines;
        private LaunchControl control;
        private NaiveCaptainButton captain;
        private NaiveAutopilot autopilot;
        private Transform door, bar;
        private int runs;

        protected override void Build(DemoMode mode)
        {
            runs++;
            power = new PowerGrid();
            airlock = new Airlock();
            navigation = new Navigation(power);
            engines = new MainEngines(power, navigation, airlock);
            bool with = mode == DemoMode.With;
            control = with ? new LaunchControl(power, airlock, navigation, engines) : null;
            captain = with ? null : new NaiveCaptainButton(power, airlock, navigation, engines);
            autopilot = with ? null : new NaiveAutopilot(power, navigation, engines);

            Stage.Add(PrimitiveType.Cube, new Vector3(0.2f, -0.4f, 0f), new Vector3(10.4f, 0.2f, 6f), spaceColor);
            var random = new System.Random(7);
            for (int i = 0; i < 60; i++)
                Stage.Add(PrimitiveType.Sphere, new Vector3((float)random.NextDouble() * 10f - 4.8f, -0.25f,
                    (float)random.NextDouble() * 5.6f - 2.8f), Vector3.one * 0.06f, DemoUI.Hex(0xC9CEDA));

            // Hull, nose, wings and nozzles
            Stage.Add(PrimitiveType.Cube, new Vector3(-0.3f, 0.5f, 0f), new Vector3(6f, 0.7f, 1.6f), hullColor);
            Stage.Add(PrimitiveType.Sphere, new Vector3(2.7f, 0.5f, 0f), new Vector3(2f, 0.7f, 1.6f), hullColor);
            for (int z = -1; z <= 1; z += 2)
            {
                Stage.Add(PrimitiveType.Cube, new Vector3(-2f, 0.35f, z * 1.25f), new Vector3(1.6f, 0.15f, 1f), darkColor);
                Stage.Add(PrimitiveType.Cube, new Vector3(-3.45f, 0.5f, z * 0.45f), new Vector3(0.4f, 0.5f, 0.55f), darkColor);
            }
            for (int i = 0; i < 4; i++)
                modules[i] = Stage.Add(PrimitiveType.Cube, new Vector3(-2.4f + i * 1.5f, 1.1f, 0f),
                    new Vector3(1.1f, 0.5f, 1.1f), darkColor, moduleNames[i]);

            // The airlock hatch in the near side of the hull
            Stage.Add(PrimitiveType.Cube, new Vector3(0.6f, 0.45f, -0.82f), new Vector3(0.8f, 0.55f, 0.06f), DemoUI.Hex(0x05060A));
            door = Stage.Add(PrimitiveType.Cube, DoorPosition(), new Vector3(0.8f, 0.55f, 0.06f), DemoUI.Hex(0xD1A23F), "hatch");

            for (int i = 0; i < 2; i++) flames[i] = null;

            Stage.Add(PrimitiveType.Cube, new Vector3(BarX, BarHeight * 0.5f, 0.15f), new Vector3(0.5f, BarHeight, 0.1f), DemoUI.Hex(0x5A2A30));
            bar = Stage.Add(PrimitiveType.Cube, Vector3.zero, Vector3.one, litColor);
            ShowOxygen();

            Stage.Frame(new Vector3(0.2f, 0.9f, 0f), 7.6f, 35f);
            Metric("calls the client must know", with ? "1" : "4", !with);
        }

        protected override void DrawControls()
        {
            Button("Captain launch", CaptainLaunch, !engines.Firing);
            Button("Autopilot launch", AutopilotLaunch, !engines.Firing);
            Button("Open airlock", OpenAirlock);
        }

        protected override void Showcase() => AutopilotLaunch();

        private void CaptainLaunch()
        {
            if (engines.Firing) return;
            if (Mode == DemoMode.With) Play("Captain", nameof(LaunchControl), control.Launch(Destination));
            else Play("Captain", nameof(NaiveCaptainButton), captain.Press(Destination));
        }

        private void AutopilotLaunch()
        {
            if (engines.Firing) return;
            if (Mode == DemoMode.With) Play("Autopilot", nameof(LaunchControl), control.Launch(Destination));
            else Play("Autopilot", nameof(NaiveAutopilot), autopilot.Engage(Destination));
        }

        private void OpenAirlock()
        {
            Flash(airlock);
            if (airlock.Open()) Log("airlock opened directly", engines.Firing ? LogKind.Bad : LogKind.Info);
            else Log("airlock refuses: already open");
            Stage.Move(door, DoorPosition(), 0.25f);
            ShowOxygen();
        }

        private void Play(string who, string caller, LaunchResult result)
        {
            int run = ++runs;
            Flash(caller);
            Log(who + " launch");
            // The core has already run; the stage replays its steps one by one
            for (int i = 0; i < result.Steps.Count; i++)
            {
                LaunchStep step = result.Steps[i];
                Stage.After(StepTime * i, () =>
                {
                    if (run != runs) return;
                    int module = System.Array.IndexOf(subsystems, step.Subsystem);
                    Flash(step.Subsystem);
                    Stage.Tint(modules[module], step.Ok ? litColor : refusedColor);
                    Stage.Punch(modules[module]);
                    Log(step.Action + (step.Ok ? "" : " (refused)"));
                    if (step.Subsystem == nameof(Airlock)) Stage.Move(door, DoorPosition(), 0.25f);
                    if (step.Subsystem == nameof(MainEngines) && step.Ok) Ignition();
                });
            }
        }

        private void Ignition()
        {
            for (int i = 0; i < 2; i++)
            {
                if (flames[i] != null) continue;
                flames[i] = Stage.Add(PrimitiveType.Sphere, new Vector3(-4.1f, 0.5f, i * 0.9f - 0.45f),
                    new Vector3(1f, 0.35f, 0.4f), flameColor);
                Stage.Punch(flames[i]);
            }
            ShowOxygen();
            if (airlock.Oxygen < 100) Log("hatch open at ignition: oxygen lost", LogKind.Bad);
            else Log("launched with all the oxygen", LogKind.Good);
        }

        private Vector3 DoorPosition() => new Vector3(airlock.Closed ? 0.6f : 1.45f, 0.45f, -0.88f);

        private void ShowOxygen()
        {
            int oxygen = airlock.Oxygen;
            float height = Mathf.Max(0.02f, BarHeight * oxygen / 100f);
            bar.localScale = new Vector3(0.5f, height, 0.2f);
            bar.position = new Vector3(BarX, height * 0.5f, 0.05f);
            Stage.Tint(bar, oxygen < 100 ? lowColor : litColor);
            Stage.SetLabel(bar, "oxygen " + oxygen + "%");
            Metric("oxygen left", oxygen + " %", oxygen < 100);
        }
    }
}
