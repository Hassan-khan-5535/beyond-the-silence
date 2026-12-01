using System;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace BeyondTheSilence.Contracts
{
    public enum BridgeType
    {
        ready, ack, error, startGame, applySettings, gameStarted, progressUpdated,
        chapterCompleted, playerDied, returnToMenu
    }

    public sealed class BridgeMessage
    {
        public const int Version = ContractJson.Version;
        public const int MaxCharacters = 4096;
        private static readonly Regex RequestIdPattern = new Regex(@"\A[A-Za-z0-9_-]{1,64}\z");

        public string RequestId { get; }
        public BridgeType Type { get; }
        public Settings Settings { get; }
        public ProgressSummary ProgressSummary { get; }
        public bool? AudioEnabled { get; }
        public string Message { get; }
        public string Outcome { get; }

        private BridgeMessage(string id, BridgeType type, XElement payload)
        {
            RequestId = id;
            Type = type;
            string Field(string name) => ContractJson.StringValue(payload.Element(name));
            void Require(bool valid)
            {
                if (!valid) throw new FormatException("Invalid " + type + " payload");
            }

            switch (type)
            {
                case BridgeType.ready:
                    Require(Field("scene") == "Sandbox");
                    if (payload.Element("progressSummary") is XElement summary)
                        ProgressSummary = ProgressSummary.Read(summary);
                    break;
                case BridgeType.gameStarted:
                case BridgeType.chapterCompleted:
                    Require(Field("scene") == "Sandbox");
                    break;
                case BridgeType.progressUpdated:
                    Require(Field("scene") == "Sandbox");
                    ContractJson.Integer(payload.Element("percent"), 100);
                    break;
                case BridgeType.playerDied:
                    Require(Field("scene") == "Sandbox" && Field("reason") == "mock");
                    break;
                case BridgeType.returnToMenu:
                    Require(Field("reason") == "back" || Field("reason") == "button");
                    break;
                case BridgeType.error:
                    Require(Field("code").Length > 0);
                    break;
                case BridgeType.applySettings:
                    var audio = Field("audio");
                    Require(audio == "on" || audio == "off");
                    AudioEnabled = audio == "on";
                    if (payload.Element("settings") is XElement settings)
                    {
                        Settings = Settings.Read(settings);
                        Require(Settings.AudioEnabled == AudioEnabled);
                    }
                    break;
                case BridgeType.startGame:
                    Message = Field("message");
                    Outcome = Field("outcome");
                    Require(Field("scene") == "Sandbox" && !string.IsNullOrWhiteSpace(Message) &&
                        Message.Length <= 120 && (Outcome == "none" || Outcome == "complete" || Outcome == "die"));
                    break;
            }
        }

        public static BridgeMessage Decode(string json)
        {
            if (TryDecode(json, out var message, out _, out var code))
                return message;
            throw new FormatException(code);
        }

        public static bool TryDecode(string json, out BridgeMessage message, out string requestId, out string error)
        {
            message = null;
            requestId = "invalid_request";
            error = "invalid_message";
            if (json == null || json.Length > MaxCharacters)
                return false;

            try
            {
                var data = ContractJson.Parse(json);
                var id = ContractJson.StringValue(data.Element("requestId"));
                if (!RequestIdPattern.IsMatch(id))
                    return false;
                requestId = id;
                var payload = ContractJson.RequireType(data.Element("payload"), "object");
                error = "unsupported_version";
                ContractJson.RequireVersion(data);
                error = "unsupported_type";
                var name = ContractJson.StringValue(data.Element("type"));
                if (!Enum.TryParse<BridgeType>(name, out var type) || !Enum.IsDefined(typeof(BridgeType), type) ||
                    type.ToString() != name)
                    return false;
                error = type switch
                {
                    BridgeType.applySettings => "invalid_settings",
                    BridgeType.startGame => "invalid_start",
                    _ => "invalid_message"
                };
                message = new BridgeMessage(id, type, payload);
                error = null;
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
