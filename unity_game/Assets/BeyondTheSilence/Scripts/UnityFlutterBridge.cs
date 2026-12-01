using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BeyondTheSilence.Contracts;
using UnityEngine;

namespace BeyondTheSilence
{
    public sealed class UnityFlutterBridge : MonoBehaviour
    {
        private const int Version = BridgeMessage.Version;
        private readonly HashSet<string> requests = new HashSet<string>();
        private Action<string> displayMessage;
        private int eventNumber;
        private bool ready;
        private bool started;
        private bool returning;
        private bool hasAudioFocus;
        private bool audioEnabled = true;

        public void Connect(Action<string> showMessage)
        {
            if (ready)
                return;

            displayMessage = showMessage;
            ready = true;
            UpdateAudio();
            var summary = ReadCampaignSummary();
            var snapshot = summary == null ? "" : ",\"progressSummary\":" + summary.Encode();
            var id = "unity_" + ++eventNumber;
            SendWire(id, "ready", $"{{\"version\":{Version},\"requestId\":\"{id}\",\"type\":\"ready\"," +
                $"\"payload\":{{\"scene\":\"Sandbox\"{snapshot}}}}}");
        }

        public void Receive(string json)
        {
            if (!BridgeMessage.TryDecode(json, out var message, out var id, out var error))
            {
                Error(id, error);
                return;
            }

            if (!ready || returning)
                Error(id, "not_ready");
            else if (requests.Contains(id))
                Error(id, "duplicate_request");
            else if (requests.Count >= 256)
                Error(id, "request_limit");
            else
            {
                requests.Add(id);
                Dispatch(message);
            }
        }

        private void Dispatch(BridgeMessage message)
        {
            var id = message.RequestId;
            switch (message.Type)
            {
                case BridgeType.applySettings:
                    audioEnabled = message.AudioEnabled == true;
                    UpdateAudio();
                    Send(id, "ack", new EventData());
                    break;
                case BridgeType.startGame:
                    if (started)
                    {
                        Error(id, "already_started");
                        return;
                    }
                    started = true;
                    displayMessage(JsonUtility.ToJson(new StartDisplay { message = message.Message, outcome = message.Outcome }));
                    Send(id, "ack", new EventData());
                    EmitEvent("gameStarted", new EventData { scene = "Sandbox" });
                    EmitEvent("progressUpdated", new EventData { scene = "Sandbox", percent = 10 });
                    if (message.Outcome == "complete")
                        EmitEvent("chapterCompleted", new EventData { scene = "Sandbox" });
                    else if (message.Outcome == "die")
                        EmitEvent("playerDied", new EventData { scene = "Sandbox", reason = "mock" });
                    break;
                default:
                    Error(id, "unsupported_type");
                    break;
            }
        }

        private static ProgressSummary ReadCampaignSummary()
        {
            var path = Path.Combine(Application.persistentDataPath, "campaign", "progress-summary.json");
            try
            {
                using var file = File.OpenRead(path);
                if (file.Length > BridgeMessage.MaxCharacters)
                    throw new FormatException("Campaign summary too large");
                using var reader = new StreamReader(file, new UTF8Encoding(false, true), false);
                return ProgressSummary.Decode(reader.ReadToEnd());
            }
            catch (FileNotFoundException) { return ProgressSummary.Empty; }
            catch (DirectoryNotFoundException) { return ProgressSummary.Empty; }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                error is FormatException || error is DecoderFallbackException)
            {
                Debug.LogWarning("Unity could not read the campaign summary. The existing file was preserved.");
                return null;
            }
        }

        public void ReturnToMenu(string reason)
        {
            if (!ready || returning)
                return;

            returning = true;
            EmitEvent("returnToMenu", new EventData { reason = reason == "back" ? "back" : "button" });
        }

        public void SetAudioFocus(string value)
        {
            hasAudioFocus = value == "on";
            UpdateAudio();
        }

        private void UpdateAudio() => AudioListener.volume = audioEnabled && hasAudioFocus ? 1f : 0f;

        private void Error(string id, string code) => Send(id, "error", new EventData { code = code });

        private void EmitEvent(string type, EventData payload) => Send("unity_" + ++eventNumber, type, payload);

        private static void Send(string id, string type, EventData payload)
        {
            var json = JsonUtility.ToJson(new Response { version = Version, requestId = id, type = type, payload = payload });
            SendWire(id, type, json);
        }

        private static void SendWire(string id, string type, string json)
        {
            Debug.Log($"UnityFlutterBridge {type} {id}");
#if UNITY_ANDROID && !UNITY_EDITOR
            using var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = unity.GetStatic<AndroidJavaObject>("currentActivity");
            activity.Call("onUnityMessage", json);
#endif
        }

        [Serializable]
        private sealed class StartDisplay
        {
            public string scene = "Sandbox";
            public string message;
            public string outcome;
        }

        [Serializable]
        private sealed class Response
        {
            public int version;
            public string requestId;
            public string type;
            public EventData payload;
        }

        [Serializable]
        private sealed class EventData
        {
            public string scene;
            public int percent;
            public string reason;
            public string code;
        }
    }
}
