using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BeyondTheSilence.Contracts;
using NUnit.Framework;
using UnityEngine;

namespace BeyondTheSilence.Tests
{
    public sealed class CampaignContractTests
    {
        [Serializable]
        private sealed class FixtureSet { public Fixture[] cases; }

        [Serializable]
        public sealed class Fixture
        {
            public string model;
            public string name;
            public bool valid;
            public string wire;
        }

        public static IEnumerable<TestCaseData> Fixtures()
        {
            var repository = Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));
            var file = Path.Combine(repository, "contracts", "campaign-v1-fixtures.json");
            foreach (var fixture in JsonUtility.FromJson<FixtureSet>(File.ReadAllText(file)).cases)
                yield return new TestCaseData(fixture).SetName(fixture.model + " / " + fixture.name);
        }

        [TestCaseSource(nameof(Fixtures))]
        public void SharedFixture(Fixture fixture)
        {
            if (!fixture.valid)
            {
                Assert.Throws<FormatException>(() => Decode(fixture));
                return;
            }

            switch (Decode(fixture))
            {
                case Settings settings:
                    CheckSettings(settings);
                    break;
                case ProgressSummary summary:
                    CheckSummary(summary, fixture.wire);
                    break;
                case BridgeMessage message:
                    switch (message.Type)
                    {
                        case BridgeType.ready:
                            Assert.That(message.RequestId, Is.EqualTo("unity_1"));
                            if (fixture.name == "legacy ready")
                                Assert.That(message.ProgressSummary, Is.Null);
                            else
                                CheckSummary(message.ProgressSummary, fixture.wire);
                            break;
                        case BridgeType.applySettings:
                            Assert.That(message.RequestId, Is.EqualTo("flutter_1"));
                            CheckSettings(message.Settings);
                            break;
                        default:
                            Assert.Fail("Unexpected bridge fixture type");
                            break;
                    }
                    break;
            }
        }

        private static object Decode(Fixture fixture) => fixture.model switch
        {
            "settings" => Settings.Decode(fixture.wire),
            "progress" => ProgressSummary.Decode(fixture.wire),
            "bridge" => BridgeMessage.Decode(fixture.wire),
            _ => throw new InvalidOperationException("Unknown fixture model " + fixture.model)
        };

        private static void CheckSettings(Settings settings)
        {
            Assert.That(settings.AudioEnabled, Is.False);
            Assert.That(settings.Difficulty, Is.EqualTo(Difficulty.Survival));
        }

        private static void CheckSummary(ProgressSummary summary, string wire)
        {
            var empty = wire.Contains("\"lastRunId\":null");
            Assert.That(summary.Revision, Is.EqualTo(empty ? 0 : 42));
            Assert.That(summary.CompletedChapters, Is.EqualTo(
                empty ? Array.Empty<ChapterId>() : new[] { ChapterId.Chapter01, ChapterId.Chapter03 }));
            Assert.That(summary.LastRunId?.Value, Is.EqualTo(empty ? null : "a36d2431-1f6f-4b63-b765-76ad9182a9a1"));
            var roundTrip = ProgressSummary.Decode(summary.Encode());
            Assert.That(roundTrip.Revision, Is.EqualTo(summary.Revision));
            Assert.That(roundTrip.CompletedChapters.SequenceEqual(summary.CompletedChapters), Is.True);
            Assert.That(roundTrip.LastRunId?.Value, Is.EqualTo(summary.LastRunId?.Value));
        }
    }
}
