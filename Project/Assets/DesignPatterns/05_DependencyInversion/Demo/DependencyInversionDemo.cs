using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D05_DependencyInversion
{
    /// <summary>A tower must report six intruders, with or without fog.</summary>
    public sealed partial class DependencyInversionDemo : DemoBase
    {
        private const int HearingThreshold = 4;

        private static readonly string[] sensorNames = { "Radar", "Sound" };
        private static readonly int[] noises = { 8, 6, 1, 7, 9, 5 };
        private static readonly Vector2[] spots =
        {
            new Vector2(-4.4f, 2.4f), new Vector2(4.2f, 2.8f), new Vector2(-4f, -1f),
            new Vector2(4.4f, -0.6f), new Vector2(-1.8f, -3.2f), new Vector2(2.2f, -2.8f)
        };
        private static readonly Color groundColor = DemoUI.Hex(0x2F4A3A);
        private static readonly Color fogGroundColor = DemoUI.Hex(0x7C8694);
        private static readonly Color fogColor = DemoUI.Hex(0xB4BDC9);
        private static readonly Color stoneColor = DemoUI.Hex(0x8C93A6);
        private static readonly Color roofColor = DemoUI.Hex(0xB0553F);
        private static readonly Color intruderColor = DemoUI.Hex(0x8A5CC2);
        private static readonly Color seenColor = DemoUI.Hex(0xF2C14E);
        private static readonly Vector3 lookout = new Vector3(0f, 3.1f, 0.6f);

        private readonly List<Intruder> intruders = new List<Intruder>();
        private readonly Transform[] bodies = new Transform[6];
        private readonly Transform[] heads = new Transform[6];
        private readonly Transform[] beams = new Transform[6];
        private readonly List<Transform> puffs = new List<Transform>();
        private RadarSensor radar;
        private SoundSensor sound;
        private Watchtower tower;
        private NaiveWatchtower naive;
        private Transform ground, sensorTop;
        private bool fog;
        private int selected;
        private float time;

        protected override void Build(DemoMode mode)
        {
            bool with = mode == DemoMode.With;
            radar = with ? new RadarSensor() : null;
            sound = with ? new SoundSensor(HearingThreshold) : null;
            naive = with ? null : new NaiveWatchtower();
            fog = false;
            time = 0f;
            selected = 0;
            tower = with ? new Watchtower(radar) : null;
            puffs.Clear();
            intruders.Clear();

            ground = Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.15f, 0f), new Vector3(12f, 0.3f, 9f), groundColor);
            Stage.Add(PrimitiveType.Cylinder, new Vector3(0f, 0.25f, 0.6f), new Vector3(2f, 0.25f, 2f), stoneColor * 0.8f);
            Stage.Add(PrimitiveType.Cylinder, new Vector3(0f, 1.5f, 0.6f), new Vector3(1.1f, 1.2f, 1.1f), stoneColor);
            Stage.Add(PrimitiveType.Cylinder, new Vector3(0f, 2.8f, 0.6f), new Vector3(1.7f, 0.12f, 1.7f), roofColor);
            for (int i = 0; i < 6; i++)
            {
                float angle = i * Mathf.PI / 3f;
                Stage.Add(PrimitiveType.Cube, lookout + new Vector3(Mathf.Cos(angle) * 0.7f, 0f, Mathf.Sin(angle) * 0.7f),
                    Vector3.one * 0.25f, stoneColor);
            }
            sensorTop = Stage.Add(PrimitiveType.Sphere, lookout + Vector3.up * 0.35f, Vector3.one, seenColor);
            for (int i = 0; i < 10; i++)
            {
                var at = new Vector3(-5.5f + i * 1.22f, 0.5f, 4.1f);
                Stage.Add(PrimitiveType.Cylinder, at, new Vector3(0.2f, 0.5f, 0.2f), DemoUI.Hex(0x6E4526));
                Stage.Add(PrimitiveType.Sphere, at + Vector3.up * 0.8f, Vector3.one * (0.8f + i % 3 * 0.15f), DemoUI.Hex(0x3F6B47));
            }

            for (int i = 0; i < 6; i++)
            {
                intruders.Add(new Intruder(noises[i]));
                bool quiet = noises[i] < HearingThreshold;
                float scale = quiet ? 0.8f : 1f;
                bodies[i] = Stage.Add(PrimitiveType.Capsule, Spot(i, 0.55f), new Vector3(0.6f, 0.5f, 0.6f) * scale, intruderColor);
                heads[i] = Stage.Add(PrimitiveType.Sphere, Spot(i, 1.2f), Vector3.one * (0.42f * scale), intruderColor,
                    quiet ? "sneaking" : "noise " + noises[i]);
                beams[i] = null;
            }

            ShowSensor();
            Stage.Frame(new Vector3(0f, 0.9f, 0f), 9f, 40f);
            Metric("missed", "0 of 0");
        }

        protected override void Tick(float dt)
        {
            time += dt;
            for (int i = 0; i < 6; i++)
            {
                bodies[i].position = Spot(i, 0.55f);
                heads[i].position = Spot(i, 1.2f);
                if (beams[i] != null) Stage.Stretch(beams[i], lookout, heads[i].position, 0.06f);
            }
        }

        protected override void DrawControls()
        {
            Toggle("Fog", fog, SetFog);
            if (Mode == DemoMode.With) Choice("Sensor", selected, sensorNames, SelectSensor);
            else Button("Sensor: radar, built in", () => { }, false);
            Button("Scan", Scan);
        }

        protected override void Showcase()
        {
            SetFog(true);
            SelectSensor(1);
            Stage.After(0.4f, Scan);
        }

        private void SetFog(bool value)
        {
            fog = value;
            if (Mode == DemoMode.With) radar.Fog = value;
            else naive.Fog = value;

            ClearBeams();
            Stage.Tint(ground, value ? fogGroundColor : groundColor);
            foreach (Transform puff in puffs) Stage.Remove(puff);
            puffs.Clear();
            if (value)
                for (int i = 0; i < 12; i++)
                    puffs.Add(Stage.Add(PrimitiveType.Sphere, new Vector3(-5.2f + i * 0.95f, 0.15f, i % 3 * 2.6f - 3.6f),
                        new Vector3(1.5f, 0.35f, 0.9f), fogColor));
            Log(value ? "Fog rolls in" : "The fog lifts");
        }

        private void SelectSensor(int sensor)
        {
            // Without the principle there is nowhere to pass it
            if (Mode != DemoMode.With) return;
            selected = sensor;
            tower = new Watchtower(sensor == 0 ? (ITargetSensor)radar : sound);
            ClearBeams();
            ShowSensor();
            Log("Tower built with the " + sensorNames[sensor].ToLowerInvariant() + " sensor");
        }

        private void Scan()
        {
            ClearBeams();
            Report report;
            if (Mode == DemoMode.With)
            {
                Flash(tower);
                Flash(selected == 0 ? (object)radar : sound);
                report = tower.Scan(intruders);
            }
            else
            {
                Flash(naive);
                Flash(nameof(NaiveRadar));
                report = naive.Scan(intruders);
            }

            Stage.Punch(sensorTop);
            foreach (Intruder intruder in report.Detected)
            {
                int i = intruders.IndexOf(intruder);
                beams[i] = Stage.Line(lookout, heads[i].position, seenColor, 0.06f);
                Stage.Tint(bodies[i], seenColor);
                Stage.Tint(heads[i], seenColor);
                Stage.Punch(heads[i]);
            }
            Metric("missed", report.Missed + " of " + intruders.Count, report.Missed > 1);
            Log("Scan: " + report.Detected.Count + " reported, " + report.Missed + " missed",
                report.Missed > 1 ? LogKind.Bad : LogKind.Good);
        }

        private void ClearBeams()
        {
            for (int i = 0; i < 6; i++)
            {
                if (beams[i] != null) Stage.Remove(beams[i]);
                beams[i] = null;
                Stage.Tint(bodies[i], intruderColor);
                Stage.Tint(heads[i], intruderColor);
            }
        }

        private void ShowSensor()
        {
            bool listening = selected == 1;
            sensorTop.localScale = listening ? new Vector3(0.9f, 0.9f, 0.45f) : new Vector3(1.2f, 0.35f, 1.2f);
            Stage.Tint(sensorTop, listening ? DemoUI.Accent : DemoUI.Hex(0x6FA8DC));
            Stage.SetLabel(sensorTop, listening ? "sound sensor" : "radar");
        }

        private Vector3 Spot(int i, float height) =>
            new Vector3(spots[i].x + Mathf.Sin(time * 0.7f + i) * 0.7f, height, spots[i].y);
    }
}
