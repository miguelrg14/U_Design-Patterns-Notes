using System.Collections.Generic;
using UnityEngine;

namespace DesignPatterns.D26_TemplateMethod
{
    /// <summary>Every boss attack should warn, strike and recover.</summary>
    public sealed partial class TemplateMethodDemo : DemoBase
    {
        private const float TimelineLeft = -4.6f, UnitsPerSecond = 3.7f;

        private static readonly Vector3 heroStart = new Vector3(1.6f, 0f, 0.4f);
        private static readonly Vector3 heroSafe = new Vector3(2.8f, 0f, -1.6f);

        private static readonly Color floorColor = DemoUI.Hex(0x3A3548);
        private static readonly Color wallColor = DemoUI.Hex(0x272432);
        private static readonly Color trackColor = DemoUI.Hex(0x1C1F2B);
        private static readonly Color bossColor = DemoUI.Hex(0x8E3B46);
        private static readonly Color hornColor = DemoUI.Hex(0xE8D8B0);
        private static readonly Color heroColor = DemoUI.Hex(0x4C8FD6);
        private static readonly Color skinColor = DemoUI.Hex(0xE8C39E);
        private static readonly Color hurtColor = DemoUI.Hex(0xE0533D);
        private static readonly Color warnColor = DemoUI.Hex(0xE0A458);
        private static readonly Color strikeColor = DemoUI.Hex(0xE0533D);
        private static readonly Color fireColor = DemoUI.Hex(0xF2842A);
        private static readonly Color restColor = DemoUI.Hex(0x6E7891);

        private readonly List<Transform> blocks = new List<Transform>();
        private readonly List<Transform> effects = new List<Transform>();
        private Transform body, head, arm, heroBody, heroHead;
        private bool busy, dodged;
        private int unfair;
        private float timeline;

        protected override void Build(DemoMode mode)
        {
            blocks.Clear();
            effects.Clear();
            busy = false;
            unfair = 0;
            BuildScene();
            Stage.Frame(new Vector3(0f, 0.6f, -0.4f), 8.4f);
            Metric("warning seconds", "-");
            Metric("unfair hits", "0");
        }

        protected override void DrawControls()
        {
            Button("Slam", Slam, !busy);
            Button("Breath", Breath, !busy);
        }

        protected override void Showcase() => Breath();

        private void Slam()
        {
            if (Mode == DemoMode.With)
            {
                var turn = new SlamTurn();
                Play(turn, turn.Run());
            }
            else
            {
                var turn = new NaiveSlamTurn();
                Play(turn, turn.Run());
            }
        }

        private void Breath()
        {
            if (Mode == DemoMode.With)
            {
                var turn = new BreathTurn();
                Play(turn, turn.Run());
            }
            else
            {
                var turn = new NaiveBreathTurn();
                Play(turn, turn.Run());
            }
        }

        private void Play(object turn, IReadOnlyList<TurnStep> steps)
        {
            busy = true;
            dodged = false;
            timeline = TimelineLeft;
            foreach (Transform block in blocks) Stage.Remove(block);
            blocks.Clear();
            ClearEffects();
            MoveHero(heroStart, 0f);
            Stage.Tint(heroBody, heroColor);
            Stage.SetLabel(heroHead, "hero");

            float warning = steps[0].Name == TurnStep.Telegraph ? steps[0].Seconds : 0f;
            Metric("warning seconds", warning.ToString("0.0") + " s", warning < BossTurn.ReactionSeconds);
            PlayStep(turn, steps, 0);
        }

        private void PlayStep(object turn, IReadOnlyList<TurnStep> steps, int index)
        {
            if (index == steps.Count)
            {
                busy = false;
                return;
            }
            TurnStep step = steps[index];
            bool shared = step.Name == TurnStep.Telegraph || step.Name == TurnStep.Recover;
            // With the pattern, the shared steps come from the base class
            if (Mode == DemoMode.With && shared) Flash(nameof(BossTurn));
            else Flash(turn);
            AddBlock(step);
            Log(step.Name + ", " + step.Seconds.ToString("0.0") + " s");

            if (step.Name == TurnStep.Telegraph) Warn(step.Seconds);
            else if (step.Name == TurnStep.Recover) Recover();
            else if (step.Name == "fire") Burn();
            else Hit(step.Name);

            Stage.After(step.Seconds, () => PlayStep(turn, steps, index + 1));
        }

        private void Warn(float seconds)
        {
            effects.Add(Stage.Add(PrimitiveType.Cylinder, heroStart + Vector3.up * 0.01f, new Vector3(2.2f, 0.02f, 2.2f), warnColor, "danger"));
            Stage.Punch(head);
            Stage.Move(arm, new Vector3(-1f, 2.8f, 0.4f), 0.2f);
            if (seconds < BossTurn.ReactionSeconds) return;
            dodged = true;
            MoveHero(heroSafe, 0.3f);
            Log("Warned in time: the hero steps aside", LogKind.Good);
        }

        private void Hit(string attack)
        {
            ClearEffects();
            Stage.Move(arm, attack == "slam" ? new Vector3(0f, 0.3f, 0.4f) : new Vector3(-1f, 1.4f, 0.4f), 0.12f);
            if (attack == "slam")
                effects.Add(Stage.Add(PrimitiveType.Cylinder, heroStart, new Vector3(1.9f, 0.08f, 1.9f), strikeColor));
            else
            {
                var mouth = new Vector3(-1.5f, 2f, 0.4f);
                for (int i = 1; i <= 5; i++)
                {
                    Vector3 at = Vector3.Lerp(mouth, heroStart + Vector3.up * 0.6f, i / 5f);
                    effects.Add(Stage.Add(PrimitiveType.Sphere, at, Vector3.one * (0.25f + 0.2f * i), i % 2 == 0 ? fireColor : strikeColor));
                }
            }
            if (dodged) return;
            unfair++;
            Metric("unfair hits", unfair.ToString(), true);
            Stage.Tint(heroBody, hurtColor);
            Stage.SetLabel(heroHead, "hit, no warning");
            Stage.Punch(heroHead);
            Log("The hero had 0.0 s to react", LogKind.Bad);
        }

        private void Burn()
        {
            ClearEffects();
            for (int i = 0; i < 6; i++)
            {
                var at = heroStart + new Vector3((i % 3 - 1) * 0.55f, 0.25f, i / 3 * 0.6f - 0.3f);
                effects.Add(Stage.Add(PrimitiveType.Capsule, at, new Vector3(0.25f, 0.25f + 0.08f * (i % 3), 0.25f), fireColor));
            }
        }

        private void Recover()
        {
            ClearEffects();
            Stage.Move(arm, new Vector3(-1f, 1.1f, 0.4f), 0.3f);
        }

        private void ClearEffects()
        {
            foreach (Transform effect in effects) Stage.Remove(effect);
            effects.Clear();
        }

        private void MoveHero(Vector3 to, float seconds)
        {
            Stage.Move(heroBody, to + Vector3.up * 0.65f, seconds);
            Stage.Move(heroHead, to + Vector3.up * 1.45f, seconds);
        }

        private void AddBlock(TurnStep step)
        {
            float width = step.Seconds * UnitsPerSecond;
            Color color = step.Name == TurnStep.Telegraph ? warnColor
                : step.Name == TurnStep.Recover ? restColor
                : step.Name == "fire" ? fireColor : strikeColor;
            Transform block = Stage.Add(PrimitiveType.Cube, new Vector3(timeline + width * 0.5f, 0.2f, -3.4f),
                new Vector3(width - 0.08f, 0.4f, 0.8f), color, step.Name);
            Stage.Punch(block);
            blocks.Add(block);
            timeline += width;
        }

        private void BuildScene()
        {
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.2f, -0.4f), new Vector3(11f, 0.2f, 8.4f), floorColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, 1f, 3.8f), new Vector3(11f, 2.4f, 0.3f), wallColor);
            Stage.Add(PrimitiveType.Cube, new Vector3(0f, -0.05f, -3.4f), new Vector3(9.8f, 0.1f, 1.1f), trackColor);
            for (int side = -1; side <= 1; side += 2)
                for (int z = 0; z < 2; z++)
                    Stage.Add(PrimitiveType.Cylinder, new Vector3(side * 4.8f, 1f, 0.6f + z * 2.4f), new Vector3(0.6f, 1.1f, 0.6f), restColor);

            body = Stage.Add(PrimitiveType.Capsule, new Vector3(-2.4f, 1f, 0.4f), new Vector3(1.6f, 1f, 1.4f), bossColor);
            head = Stage.Add(PrimitiveType.Sphere, new Vector3(-2.2f, 2.35f, 0.4f), Vector3.one * 1.1f, bossColor, "boss");
            for (int side = -1; side <= 1; side += 2)
                Stage.Add(PrimitiveType.Cylinder, new Vector3(-2.2f, 2.95f, 0.4f + side * 0.45f), new Vector3(0.18f, 0.35f, 0.18f), hornColor);
            Stage.Add(PrimitiveType.Sphere, new Vector3(-1.7f, 2.45f, 0.1f), Vector3.one * 0.18f, warnColor);
            arm = Stage.Add(PrimitiveType.Sphere, new Vector3(-1f, 1.1f, 0.4f), Vector3.one * 0.75f, hornColor);

            heroBody = Stage.Add(PrimitiveType.Capsule, heroStart + Vector3.up * 0.65f, new Vector3(0.7f, 0.55f, 0.7f), heroColor);
            heroHead = Stage.Add(PrimitiveType.Sphere, heroStart + Vector3.up * 1.45f, Vector3.one * 0.55f, skinColor, "hero");
        }
    }
}
