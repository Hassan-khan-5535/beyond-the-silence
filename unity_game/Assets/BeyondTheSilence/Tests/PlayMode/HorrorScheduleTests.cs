using System.Collections.Generic;
using BeyondTheSilence.Player;
using NUnit.Framework;
using UnityEngine;

namespace BeyondTheSilence.Tests
{
    public sealed class HorrorScheduleTests
    {
        [Test]
        public void SameSeedAndInputsRepeatAndDifferentSeedsVary()
        {
            var config = ScriptableObject.CreateInstance<DifficultyConfig>();
            try
            {
                var profile = config.Get(HouseDifficulty.Medium);
                var seed42 = Simulate(42, profile);
                Assert.That(seed42, Is.EqualTo(Simulate(42, profile)));
                Assert.That(seed42, Is.Not.EqualTo(Simulate(1337, profile)));
                Assert.That(new HashSet<(HorrorEventKind, float)>(seed42).Count, Is.EqualTo(seed42.Count));
                for (int index = 1; index < seed42.Count; index++)
                {
                    Assert.That(seed42[index].Item1, Is.Not.EqualTo(seed42[index - 1].Item1));
                    Assert.That(seed42[index].Item2 - seed42[index - 1].Item2, Is.InRange(35, 61));
                }
            }
            finally { Object.DestroyImmediate(config); }
        }

        [Test]
        public void AllProfilesPreserveStableIdentifiersAndChangePacing()
        {
            var config = ScriptableObject.CreateInstance<DifficultyConfig>();
            try
            {
                int previous = 0;
                foreach (var difficulty in new[] { HouseDifficulty.Easy, HouseDifficulty.Medium,
                    HouseDifficulty.Hard, HouseDifficulty.ExtraHard })
                {
                    var profile = config.Get(difficulty);
                    Assert.That(DifficultyConfig.FromIdentifier(DifficultyConfig.Identifier(difficulty)), Is.EqualTo(difficulty));
                    var events = Simulate(42, profile);
                    Assert.That(events[0].Item2, Is.InRange(15, 61));
                    int count = events.Count;
                    Assert.That(count, Is.GreaterThan(previous));
                    previous = count;
                }
                Assert.That(config.Get(DifficultyConfig.FromIdentifier("legacy")).batteryConsumption, Is.EqualTo(1));
                Assert.That(config.Get(HouseDifficulty.Medium).spareBatteries, Is.EqualTo(2));
                Assert.That(config.Get(HouseDifficulty.Medium).firstAidKits, Is.EqualTo(2));
            }
            finally { Object.DestroyImmediate(config); }
        }

        [Test]
        public void EmptyEligibilityAndRecoveryDeferWithoutConsumingAnEvent()
        {
            var config = ScriptableObject.CreateInstance<DifficultyConfig>();
            try
            {
                var schedule = new HorrorSchedule(5, config.Get(HouseDifficulty.Medium));
                float now = schedule.NextTime;
                Assert.That(schedule.TrySelect(now, 0, 0, false, out _), Is.False);
                Assert.That(schedule.NextTime, Is.EqualTo(now));
                now = schedule.NextTime;
                schedule.Recover(now);
                int knock = 1 << (int)HorrorEventKind.Knock;
                Assert.That(schedule.TrySelect(now, knock, 0, false, out _), Is.False);
                Assert.That(schedule.TrySelect(now + 3, knock, 0, false, out var kind), Is.True);
                Assert.That(kind, Is.EqualTo(HorrorEventKind.Knock));
                schedule.Complete(kind, now + 8, 0);
                Assert.That(schedule.TrySelect(schedule.NextTime, knock, 0, false, out _), Is.False);
                Assert.That(schedule.TrySelect(now + 400, knock, 0, false, out _), Is.True);
            }
            finally { Object.DestroyImmediate(config); }
        }

        private static List<(HorrorEventKind, float)> Simulate(int seed, DifficultyProfile profile)
        {
            var schedule = new HorrorSchedule(seed, profile);
            var choices = new List<(HorrorEventKind, float)>();
            for (int second = 0; second <= 900; second++)
            {
                float escalation = second / 900f;
                if (!schedule.TrySelect(second, HorrorSchedule.AllEvents, escalation, second > 425, out var kind)) continue;
                choices.Add((kind, second));
                schedule.Complete(kind, second, escalation);
            }
            return choices;
        }
    }
}
