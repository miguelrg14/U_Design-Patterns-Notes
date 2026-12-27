using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D10_Singleton
{
    /// <summary>Four emitters share a device that mixes eight voices.</summary>
    public sealed partial class SingletonDemo : DemoBase
    {
        private const int EmitterCount = 4;

        private static readonly string[] clips = { "drum", "bell", "horn", "choir" };
        private static readonly Color[] colors =
            { DemoUI.Hex(0x4A90D9), DemoUI.Hex(0xD9B44A), DemoUI.Hex(0x8A5CC2), DemoUI.Hex(0x4CAF8C) };
        private static readonly Color floorColor = DemoUI.Hex(0x232938);
        private static readonly Color rackColor = DemoUI.Hex(0x3A4258);
        private static readonly Color slotColor = DemoUI.Hex(0x141821);
        private static readonly Color coneColor = DemoUI.Hex(0x10131A);
        private static readonly Color overColor = DemoUI.Hex(0xE0533D);

        private readonly Transform[] speakers = new Transform[EmitterCount];
        private readonly List<Transform> voices = new List<Transform>();
        private readonly List<int> naiveVoices = new List<int>();
        private Emitter[] emitters;
        private NaiveEmitter[] naive;

        // Without a domain reload the instance would survive into the next Play session
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void DropPool() => VoicePool.Drop();

        protected override void Build(DemoMode mode)
        {
            voices.Clear();
            naiveVoices.Clear();
            emitters = mode == DemoMode.With ? new Emitter[EmitterCount] : null;
            naive = mode == DemoMode.Without ? new NaiveEmitter[EmitterCount] : null;

            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.4f, 0f), new Vector3(11f, 0.2f, 7.4f), floorColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.1f, 1.2f), new Vector3(9.8f, 0.4f, 1.6f), rackColor);
            for (int i = 0; i < VoicePool.Capacity; i++)
                Stage.Add(PrimitiveType.Cube, new Vector3(SlotX(i), 0.12f, 1.2f), new Vector3(1f, 0.1f, 1.1f), slotColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.2f, 0.25f), new Vector3(3.2f, 0.2f, 0.3f), rackColor,
                "device: " + VoicePool.Capacity + " voices");

            for (int i = 0; i < EmitterCount; i++)
            {
                if (mode == DemoMode.With) emitters[i] = new Emitter(clips[i]);
                else naive[i] = new NaiveEmitter(clips[i]);

                var at = new Vector3((i - 1.5f) * 2.5f, 0f, -2.1f);
                speakers[i] = Stage.Add(PrimitiveType.Cube, at + Vector3.up * 0.6f, new Vector3(1.3f, 1.4f, 0.9f), colors[i],
                    (i + 1) + ". " + clips[i]);
                Stage.Add(PrimitiveType.Sphere, at + new Vector3(0f, 0.4f, -0.45f), new Vector3(0.8f, 0.8f, 0.2f), coneColor);
                Stage.Add(PrimitiveType.Sphere, at + new Vector3(0f, 1.0f, -0.45f), new Vector3(0.35f, 0.35f, 0.15f), coneColor);
            }
            Stage.Frame(new Vector3(0f, 0.8f, -0.4f), 8f);
            ShowVoices();

            int leftOver = mode == DemoMode.With ? VoicePool.Instance.InUse : 0;
            Metric("left over after reset", leftOver.ToString(), leftOver > 0);
            if (leftOver > 0) Log(leftOver + " voices survived the reset: the instance is global", LogKind.Bad);
        }

        protected override void DrawControls()
        {
            for (int i = 0; i < EmitterCount; i++)
            {
                int index = i;
                Button("Play " + (i + 1), () => Play(index));
            }
            Button("Play all", PlayAll);
            Button("Stop all", StopAll);
            Button("Drop instance", DropInstance, Mode == DemoMode.With);
        }

        protected override void Showcase()
        {
            DropInstance();
            PlayAll();
            Stage.After(0.6f, PlayAll);
            Stage.After(1.2f, PlayAll);
        }

        private void Play(int index)
        {
            bool played;
            if (Mode == DemoMode.With)
            {
                Flash(emitters[index]);
                played = emitters[index].Play();
                Flash(VoicePool.Instance);
            }
            else
            {
                Flash(naive[index]);
                played = naive[index].Play();
                Flash(nameof(NaiveVoicePool));
                if (played) naiveVoices.Add(index);
            }
            Stage.Punch(speakers[index]);
            ShowVoices();

            int total = Total();
            if (!played) Log(clips[index] + " refused: no free voice", LogKind.Good);
            else if (total > VoicePool.Capacity) Log(clips[index] + " plays as voice " + total + " of 8", LogKind.Bad);
            else Log(clips[index] + " plays");
        }

        private void PlayAll()
        {
            for (int i = 0; i < EmitterCount; i++) Play(i);
        }

        private void StopAll()
        {
            if (Mode == DemoMode.With) VoicePool.Instance.Stop();
            else
                foreach (NaiveEmitter emitter in naive) emitter.Stop();
            naiveVoices.Clear();
            ShowVoices();
            Log("All voices stopped");
        }

        private void DropInstance()
        {
            if (Mode != DemoMode.With) return;
            VoicePool.Drop();
            ShowVoices();
            Metric("left over after reset", "0");
            Log("Instance dropped: the next call creates a new one");
        }

        private int Total() => Mode == DemoMode.With ? VoicePool.Instance.InUse : naiveVoices.Count;

        private static float SlotX(int slot) => (slot - 3.5f) * 1.2f;

        private void ShowVoices()
        {
            int total = Total();
            // Stops and drops remove from the end; plays add there
            while (voices.Count > total)
            {
                Stage.Remove(voices[voices.Count - 1]);
                voices.RemoveAt(voices.Count - 1);
            }
            while (voices.Count < total)
            {
                int i = voices.Count;
                int owner = Mode == DemoMode.With ? System.Array.IndexOf(clips, VoicePool.Instance.Playing[i]) : naiveVoices[i];
                bool over = i >= VoicePool.Capacity;
                var to = new Vector3(SlotX(i % VoicePool.Capacity), 0.45f + i / VoicePool.Capacity * 0.6f, 1.2f);
                Transform voice = Stage.Add(PrimitiveType.Cube, to + Vector3.up, new Vector3(0.85f, 0.5f, 0.9f),
                    over ? overColor : colors[owner]);
                Stage.Move(voice, to, 0.25f);
                voices.Add(voice);
            }
            Metric("voices playing / 8", total.ToString(), total > VoicePool.Capacity);
        }
    }
}
