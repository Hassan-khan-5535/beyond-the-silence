using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace BeyondTheSilence.Contracts
{
    public enum ChapterId { Chapter01, Chapter02, Chapter03, Chapter04, Chapter05, Chapter06 }
    public enum Difficulty { Story, Standard, Survival }

    public sealed class RunId
    {
        public string Value { get; }

        public RunId(string value)
        {
            if (!Guid.TryParseExact(value, "D", out var id) || id == Guid.Empty || id.ToString("D") != value)
                throw new FormatException("Invalid run ID");
            Value = value;
        }
    }

    public sealed class Settings
    {
        public bool AudioEnabled { get; }
        public Difficulty Difficulty { get; }

        private Settings(bool audioEnabled, Difficulty difficulty)
        {
            AudioEnabled = audioEnabled;
            Difficulty = difficulty;
        }

        public static Settings Decode(string json) => Read(ContractJson.Parse(json));

        internal static Settings Read(XElement data)
        {
            ContractJson.RequireVersion(data);
            var audio = ContractJson.StringValue(data.Element("audioEnabled"), "boolean");
            var difficulty = ContractJson.StringValue(data.Element("difficulty")) switch
            {
                "story" => Difficulty.Story,
                "standard" => Difficulty.Standard,
                "survival" => Difficulty.Survival,
                _ => throw new FormatException("Invalid difficulty")
            };
            return new Settings(audio == "true", difficulty);
        }
    }

    public sealed class ProgressSummary
    {
        private static readonly string[] ChapterNames =
            { "chapter_01", "chapter_02", "chapter_03", "chapter_04", "chapter_05", "chapter_06" };

        public static ProgressSummary Empty { get; } = new ProgressSummary(0, Array.Empty<ChapterId>(), null);
        public long Revision { get; }
        public IReadOnlyList<ChapterId> CompletedChapters { get; }
        public RunId LastRunId { get; }

        private ProgressSummary(long revision, ChapterId[] chapters, RunId lastRunId)
        {
            Revision = revision;
            CompletedChapters = Array.AsReadOnly(chapters);
            LastRunId = lastRunId;
        }

        public static ProgressSummary Decode(string json) => Read(ContractJson.Parse(json));

        internal static ProgressSummary Read(XElement data)
        {
            ContractJson.RequireVersion(data);
            var revision = ContractJson.Integer(data.Element("revision"), 9007199254740991L);
            var chapters = ContractJson.RequireType(data.Element("completedChapters"), "array")
                .Elements().Select(chapter =>
                {
                    var index = Array.IndexOf(ChapterNames, ContractJson.StringValue(chapter));
                    return index >= 0 ? (ChapterId)index : throw new FormatException("Invalid chapter ID");
                }).ToArray();
            if (chapters.Distinct().Count() != chapters.Length)
                throw new FormatException("Duplicate completed chapter");
            var lastRun = data.Element("lastRunId");
            return new ProgressSummary(revision, chapters, ContractJson.HasType(lastRun, "null")
                ? null : new RunId(ContractJson.StringValue(lastRun)));
        }

        public string Encode()
        {
            var chapters = string.Join(",", CompletedChapters.Select(chapter => "\"" + ChapterNames[(int)chapter] + "\""));
            var run = LastRunId == null ? "null" : "\"" + LastRunId.Value + "\"";
            return $"{{\"version\":1,\"revision\":{Revision.ToString(CultureInfo.InvariantCulture)}," +
                $"\"completedChapters\":[{chapters}],\"lastRunId\":{run}}}";
        }
    }

    internal static class ContractJson
    {
        internal const int Version = 1;

        internal static XElement Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new FormatException("Missing JSON");
            try
            {
                using var reader = JsonReaderWriterFactory.CreateJsonReader(Encoding.UTF8.GetBytes(json),
                    new XmlDictionaryReaderQuotas { MaxDepth = 32 });
                return XElement.Load(reader);
            }
            catch (XmlException error)
            {
                throw new FormatException("Invalid JSON", error);
            }
        }

        internal static void RequireVersion(XElement data)
        {
            RequireType(data, "object");
            if (!HasType(data.Element("version"), "number") || data.Element("version").Value != "1")
                throw new FormatException("Unsupported version");
        }

        internal static bool HasType(XElement value, string type) => (string)value?.Attribute("type") == type;

        internal static XElement RequireType(XElement value, string type) =>
            HasType(value, type) ? value : throw new FormatException("Expected " + type);

        internal static string StringValue(XElement value, string type = "string") => RequireType(value, type).Value;

        internal static long Integer(XElement value, long max)
        {
            if (!long.TryParse(StringValue(value, "number"), NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out var number) || number < 0 || number > max)
                throw new FormatException("Invalid integer");
            return number;
        }
    }
}
