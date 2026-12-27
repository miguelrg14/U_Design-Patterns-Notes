using UnityEngine;

namespace DesignPatterns.D21_Mediator
{
    /// <summary>A vault room; the lines on the floor are the references between the devices.</summary>
    public sealed partial class MediatorDemo : DemoBase
    {
        private const float GateZ = 2.9f, WireWidth = 0.09f;

        private static readonly Vector3 leverAt = new Vector3(-3.4f, 0f, -1.8f);
        private static readonly Vector3 gateAt = new Vector3(0f, 0f, GateZ);
        private static readonly Vector3 lampAt = new Vector3(3.4f, 0f, -1.8f);
        private static readonly Vector3 sirenAt = new Vector3(3.5f, 0f, 2f);
        private static readonly Vector3 directorAt = new Vector3(0f, 0f, 0f);

        private static readonly Color floorColor = DemoUI.Hex(0x333B4F);
        private static readonly Color wallColor = DemoUI.Hex(0x6E6A7C);
        private static readonly Color vaultColor = DemoUI.Hex(0x141722);
        private static readonly Color goldColor = DemoUI.Hex(0xF2C14E);
        private static readonly Color metalColor = DemoUI.Hex(0xB7BCC9);
        private static readonly Color darkLampColor = DemoUI.Hex(0x4A5066);
        private static readonly Color quietColor = DemoUI.Hex(0x7A3A34);
        private static readonly Color alarmColor = DemoUI.Hex(0xFF4A32);
        private static readonly Color wireColor = DemoUI.Hex(0x8C93A8);
        private static readonly Color directorColor = DemoUI.Hex(0x4FB3D9);

        private readonly Transform[] bars = new Transform[5];
        private VaultDirector director;
        private NaiveLever naiveLever;
        private NaiveGate naiveGate;
        private NaiveLamp naiveLamp;
        private NaiveSiren naiveSiren;
        private Transform handle, knob, bulb, siren, console;
        private Transform leverWire, gateWire, lampWire, sirenWire;
        private int openedInAlarm;
        private float blink;

        private bool Sounding => Mode == DemoMode.With ? director.Siren.IsSounding : naiveSiren.IsSounding;
        private bool Open => Mode == DemoMode.With ? director.Gate.IsOpen : naiveGate.IsOpen;
        private bool Lit => Mode == DemoMode.With ? director.Lamp.IsLit : naiveLamp.IsLit;
        private bool Down => Mode == DemoMode.With ? director.Lever.IsDown : naiveLever.IsDown;

        protected override void Build(DemoMode mode)
        {
            openedInAlarm = 0;
            BuildRoom();
            if (mode == DemoMode.With)
            {
                director = new VaultDirector();
                director.Lever.Changed += ShowLever;
                director.Gate.Changed += ShowGate;
                director.Lamp.Changed += ShowLamp;
                director.Siren.Changed += ShowSiren;
                console = Stage.Add(PrimitiveType.Cylinder, directorAt + Vector3.up * 0.35f, new Vector3(1f, 0.35f, 1f),
                    directorColor, "director");
                leverWire = Wire(leverAt, directorAt);
                gateWire = Wire(directorAt, gateAt);
                lampWire = Wire(directorAt, lampAt);
                sirenWire = Wire(sirenAt, directorAt);
            }
            else
            {
                director = null;
                naiveGate = new NaiveGate();
                naiveLamp = new NaiveLamp();
                naiveLever = new NaiveLever(naiveGate, naiveLamp);
                naiveSiren = new NaiveSiren(naiveGate);
                naiveLever.Changed += ShowLever;
                naiveGate.Changed += ShowGate;
                naiveLamp.Changed += ShowLamp;
                naiveSiren.Changed += ShowSiren;
                leverWire = Wire(leverAt, gateAt);
                lampWire = Wire(leverAt, lampAt);
                sirenWire = Wire(sirenAt, gateAt);
                gateWire = null;
            }
            Stage.Frame(new Vector3(0f, 0.3f, 0.2f), 8.2f, 45f);
            ShowMetric();
        }

        protected override void DrawControls()
        {
            Button("Pull lever", Pull);
            Button("Start siren", StartSiren, !Sounding);
            Button("Stop siren", StopSiren, Sounding);
        }

        protected override void Showcase()
        {
            StartSiren();
            Stage.After(1f, Pull);
        }

        protected override void Tick(float dt)
        {
            if (!Sounding) return;
            blink += dt;
            Stage.Tint(siren, blink % 0.5f < 0.25f ? alarmColor : quietColor);
        }

        private void Pull()
        {
            bool wasOpen = Open;
            if (Mode == DemoMode.With)
            {
                director.Lever.Pull();
                if (Sounding) Log("alarm: director keeps the gate shut", LogKind.Good);
            }
            else naiveLever.Pull();

            if (Sounding && Open && !wasOpen)
            {
                openedInAlarm++;
                Log("gate opened while the siren sounds", LogKind.Bad);
            }
            ShowMetric();
        }

        private void StartSiren()
        {
            if (Mode == DemoMode.With) director.Siren.Start();
            else naiveSiren.Start();
            Log("siren started");
        }

        private void StopSiren()
        {
            if (Mode == DemoMode.With) director.Siren.Stop();
            else naiveSiren.Stop();
            Log("siren stopped");
        }

        private void ShowLever()
        {
            if (Mode == DemoMode.With)
            {
                Flash(director.Lever);
                Flash(director);
            }
            else Flash(naiveLever);
            AimLever();
            Pulse(leverWire);
            Log("lever " + (Down ? "down" : "up"));
        }

        private void ShowGate()
        {
            if (Mode == DemoMode.With) Flash(director.Gate);
            else Flash(naiveGate);
            for (int i = 0; i < bars.Length; i++)
                Stage.Move(bars[i], BarAt(i, Open), 0.35f);
            TintBars();
            // Without a director the wire that pulses is the one of whoever called
            Pulse(gateWire != null ? gateWire : Sounding && !Open ? sirenWire : leverWire);
            Log("gate " + (Open ? "opens" : "shuts"));
        }

        private void ShowLamp()
        {
            if (Mode == DemoMode.With) Flash(director.Lamp);
            else Flash(naiveLamp);
            Stage.Tint(bulb, Lit ? goldColor : darkLampColor);
            Stage.Punch(bulb);
            Pulse(lampWire);
        }

        private void ShowSiren()
        {
            if (Mode == DemoMode.With)
            {
                Flash(director.Siren);
                Flash(director);
            }
            else Flash(naiveSiren);
            Stage.Tint(siren, Sounding ? alarmColor : quietColor);
            Stage.SetLabel(siren, Sounding ? "siren: ALARM" : "siren");
            Stage.Punch(siren);
            TintBars();
            Pulse(sirenWire);
        }

        // Red bars: the gate is open in the middle of an alarm
        private void TintBars()
        {
            foreach (Transform bar in bars) Stage.Tint(bar, Open && Sounding ? alarmColor : metalColor);
        }

        private void Pulse(Transform wire)
        {
            Stage.Tint(wire, goldColor);
            Stage.After(0.5f, () => Stage.Tint(wire, wireColor));
            if (console != null && Mode == DemoMode.With) Stage.Punch(console);
        }

        private void ShowMetric()
        {
            Metric("gate opened during alarm", openedInAlarm.ToString(), openedInAlarm > 0);
        }

        private Transform Wire(Vector3 from, Vector3 to) =>
            Stage.Line(from + Vector3.up * 0.04f, to + Vector3.up * 0.04f, wireColor, WireWidth);

        private static Vector3 BarAt(int index, bool open) =>
            new Vector3((index - 2) * 0.5f, open ? 2.45f : 0.9f, GateZ);

        private void AimLever()
        {
            Vector3 pivot = leverAt + Vector3.up * 0.5f;
            Vector3 tip = pivot + new Vector3(0f, 0.8f, Down ? -0.6f : 0.6f);
            Stage.Stretch(handle, pivot, tip, 0.14f);
            knob.position = tip;
        }

        private void BuildRoom()
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.15f, 0.2f), new Vector3(9.4f, 0.3f, 7f), floorColor);
            for (int side = -1; side <= 1; side += 2)
                Stage.Add(PrimitiveType.Cube, new Vector3(side * 3.05f, 1f, GateZ + 0.3f), new Vector3(3.3f, 2f, 0.4f), wallColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, 0.9f, GateZ + 0.55f), new Vector3(2.8f, 1.8f, 0.1f), vaultColor);
            for (int i = 0; i < 3; i++)
                Stage.Add(PrimitiveType.Cube, new Vector3((i - 1) * 0.7f, 0.2f, GateZ + 0.35f), new Vector3(0.55f, 0.4f, 0.3f), goldColor);
            for (int i = 0; i < bars.Length; i++)
                bars[i] = Stage.Add(PrimitiveType.Cylinder, BarAt(i, false), new Vector3(0.16f, 0.9f, 0.16f), metalColor,
                    i == 2 ? "gate" : "");

            Stage.Add(PrimitiveType.Cube, leverAt + Vector3.up * 0.25f, new Vector3(0.8f, 0.5f, 1.1f), wallColor, "lever");
            handle = Stage.Add(PrimitiveType.Cube, leverAt, Vector3.one, metalColor);
            knob = Stage.Add(PrimitiveType.Sphere, leverAt, Vector3.one * 0.35f, goldColor);
            Vector3 pivot = leverAt + Vector3.up * 0.5f;
            Stage.Stretch(handle, pivot, pivot + new Vector3(0f, 0.8f, 0.6f), 0.14f);
            knob.position = pivot + new Vector3(0f, 0.8f, 0.6f);

            Stage.Add(PrimitiveType.Cylinder, lampAt + Vector3.up * 0.6f, new Vector3(0.18f, 0.6f, 0.18f), metalColor);
            bulb = Stage.Add(PrimitiveType.Sphere, lampAt + Vector3.up * 1.5f, Vector3.one * 0.7f, darkLampColor, "lamp");
            Stage.Add(PrimitiveType.Cylinder, sirenAt + Vector3.up * 0.5f, new Vector3(0.25f, 0.5f, 0.25f), metalColor);
            siren = Stage.Add(PrimitiveType.Cylinder, sirenAt + Vector3.up * 1.25f, new Vector3(0.75f, 0.28f, 0.75f),
                quietColor, "siren");
        }
    }
}
