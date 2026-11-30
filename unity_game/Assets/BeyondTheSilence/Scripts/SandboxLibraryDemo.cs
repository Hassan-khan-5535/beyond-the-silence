using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace BeyondTheSilence
{
    public sealed class SandboxLibraryDemo : MonoBehaviour
    {
        private void Start()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = unity.GetStatic<AndroidJavaObject>("currentActivity");
            using var intent = activity.Call<AndroidJavaObject>("getIntent");
            if (!intent.Call<bool>("hasExtra", "com.beyondthesilence.SANDBOX_START"))
                return;

            var payload = activity.Call<string>("sandboxReady");
            ShowPayload(payload);
            Debug.Log("Sandbox payload displayed: " + payload);
#endif
        }

        private void ShowPayload(string payload)
        {
            var overlay = new GameObject("Sandbox bridge UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            overlay.transform.SetParent(transform, false);
            overlay.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = overlay.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);

            var input = new GameObject("Sandbox bridge input", typeof(EventSystem));
            input.transform.SetParent(transform, false);
            input.AddComponent<InputSystemUIInputModule>();

            var panel = AddImage(overlay.transform, "Payload panel", new Vector2(0.12f, 0.50f),
                new Vector2(0.88f, 0.90f), new Color(0.06f, 0.08f, 0.10f, 0.95f));
            AddText(panel.transform, "Sandbox start payload", new Vector2(0.04f, 0.67f),
                new Vector2(0.96f, 0.94f), 30);
            AddText(panel.transform, payload, new Vector2(0.04f, 0.12f),
                new Vector2(0.96f, 0.66f), 24);

            var buttonImage = AddImage(overlay.transform, "Return button", new Vector2(0.32f, 0.28f),
                new Vector2(0.68f, 0.43f), new Color(0.30f, 0.20f, 0.11f));
            var button = buttonImage.gameObject.AddComponent<Button>();
            button.targetGraphic = buttonImage;
            button.onClick.AddListener(ReturnToMenu);
            AddText(button.transform, "Return to menu", Vector2.zero, Vector2.one, 26);
        }

        private static Image AddImage(Transform parent, string name, Vector2 min, Vector2 max, Color color)
        {
            var rect = AddRect(parent, name, min, max);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private static void AddText(Transform parent, string value, Vector2 min, Vector2 max, int fontSize)
        {
            var rect = AddRect(parent, "Label", min, max);
            var text = rect.gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = value;
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
        }

        private static RectTransform AddRect(Transform parent, string name, Vector2 min, Vector2 max)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static void ReturnToMenu()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = unity.GetStatic<AndroidJavaObject>("currentActivity");
            activity.Call("returnToMenu");
#endif
        }
    }
}
