using System;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    public enum HorrorEventKind
    {
        DoorSlam, DoorMovement, Knock, DistantFootsteps, Whisper,
        Flicker, Blackout, MovingDecoration, MetalDisturbance, Silhouette
    }

    public sealed class HorrorSchedule
    {
        public const int EventCount = 10;
        public const int AllEvents = (1 << EventCount) - 1;
        public const int VisibleEvents = (1 << (int)HorrorEventKind.DoorSlam) |
            (1 << (int)HorrorEventKind.DoorMovement) | (1 << (int)HorrorEventKind.Flicker) |
            (1 << (int)HorrorEventKind.Blackout) | (1 << (int)HorrorEventKind.MovingDecoration) |
            (1 << (int)HorrorEventKind.Silhouette);
        private static readonly float[] Weights = { 1.5f, 1.4f, 1.5f, 1.6f, 1.25f, 1.15f, .85f, 1.1f, 1.25f, 1.2f };
        private readonly System.Random random;
        private readonly DifficultyProfile profile;
        private readonly float[] readyAt = new float[EventCount];
        private int latest = -1, previous = -1;
        public float NextTime { get; private set; }

        public HorrorSchedule(int runSeed, DifficultyProfile profile)
        {
            random = new System.Random(runSeed ^ 0x73ae795);
            this.profile = profile;
            NextTime = Mathf.Clamp(profile.minimumCooldown * .8f, 15, 52) + Sample() * 12;
        }

        public int ReadyEvents(float elapsed, int eligible)
        {
            int ready = 0;
            for (int i = 0; i < EventCount; i++)
                if (elapsed >= readyAt[i]) ready |= eligible & (1 << i);
            int preferred = ready;
            if (latest >= 0) preferred &= ~(1 << latest);
            if (previous >= 0) preferred &= ~(1 << previous);
            return preferred != 0 ? preferred : ready;
        }

        public bool TrySelect(float elapsed, int eligible, float escalation, bool basement, out HorrorEventKind kind,
            bool preferVisual = false)
        {
            kind = default;
            if (elapsed < NextTime) return false;
            int ready = ReadyEvents(elapsed, eligible);
            float total = 0;
            for (int i = 0; i < EventCount; i++)
                if (CanSelect(i)) total += Weight(i);
            if (total <= 0)
            {
                return false;
            }

            float ticket = Sample() * total;
            for (int i = 0; i < EventCount; i++)
            {
                if (!CanSelect(i)) continue;
                ticket -= Weight(i);
                if (ticket > 0) continue;
                kind = (HorrorEventKind)i;
                return true;
            }
            return false;

            bool CanSelect(int index) => (ready & (1 << index)) != 0;

            float Weight(int index)
            {
                var type = (HorrorEventKind)index;
                float modifier = type switch
                {
                    HorrorEventKind.DoorSlam or HorrorEventKind.Blackout or HorrorEventKind.Silhouette =>
                        Mathf.Lerp(.92f, 1.65f, escalation),
                    HorrorEventKind.MetalDisturbance => basement ? 1.75f : .75f,
                    HorrorEventKind.Knock => Mathf.Lerp(1.25f, .8f, escalation),
                    _ => 1f
                };
                float visualBias = preferVisual && (VisibleEvents & (1 << index)) != 0 ? 2.35f : 1f;
                return Weights[index] * modifier * visualBias;
            }
        }

        public void Complete(HorrorEventKind kind, float elapsed, float escalation)
        {
            previous = latest;
            latest = (int)kind;
            float minimum = Mathf.Max(5, profile.minimumCooldown);
            float maximum = Mathf.Max(minimum, profile.maximumCooldown);
            float roll = Mathf.Pow(Sample(), Mathf.Max(.1f, profile.eventFrequency));
            NextTime = elapsed + Mathf.Lerp(minimum, maximum, roll * Mathf.Lerp(1f, .78f, escalation));
            readyAt[latest] = elapsed + Mathf.Min(75, maximum * 1.15f + 4);
        }

        public void Recover(float elapsed) => NextTime = Mathf.Max(NextTime, elapsed + 3f);
        private float Sample() => (float)random.NextDouble();
    }
}
