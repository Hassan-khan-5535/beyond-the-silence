using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace BeyondTheSilence.Input
{
    [RequireComponent(typeof(MobileInputController))]
    public sealed class SandboxInputDemo : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private bool desktopFallback = true;

        private static readonly Color Surface = new(0.12f, 0.18f, 0.22f, 0.88f);
        private MobileInputController controller;
        private RectTransform safeRoot;
        public RectTransform SafeArea => safeRoot;
        private RectTransform knob;
        private Text readout;
        private Text pauseLabel;
        private Rect previousSafeArea;
        private Vector2Int previousSize;
        private Vector2 lastLook;
        private InputPress lastPress;
        private int tapCount;
        private Font font;

        private void Awake()
        {
            EnsureEventSystem(transform);
            controller = GetComponent<MobileInputController>();
            if (desktopFallback && Application.isEditor)
            {
                if (actions == null)
                    Debug.LogError("Assign the Input System action asset to enable the Sandbox desktop controls.", this);
                else
                    controller.ConfigureDesktop(actions);
            }

            var overlay = CreateRect("Input Test Canvas", transform, Vector2.zero, Vector2.one);
            var canvas = overlay.gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = overlay.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.matchWidthOrHeight = 0.5f;
            overlay.gameObject.AddComponent<GraphicRaycaster>();
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            safeRoot = CreateRect("Safe Area", overlay, Vector2.zero, Vector2.one);

            var look = Target(TouchControl.Look, new Vector2(0.5f, 0.22f), new Vector2(1, 0.82f),
                new Color(0.18f, 0.28f, 0.35f, 0.24f));
            Label("Drag to look", look, Vector2.zero, Vector2.one);

            var joystick = Target(TouchControl.Move, new Vector2(0, 0), new Vector2(0, 0), Surface);
            joystick.pivot = Vector2.zero;
            joystick.anchoredPosition = new Vector2(24, 24);
            joystick.sizeDelta = new Vector2(144, 144);
            knob = CreateRect("Knob", joystick, Vector2.one * 0.5f, Vector2.one * 0.5f);
            knob.sizeDelta = new Vector2(48, 48);
            var knobImage = knob.gameObject.AddComponent<Image>();
            knobImage.color = new Color(0.48f, 0.72f, 0.79f);
            knobImage.raycastTarget = false;

            Button(TouchControl.Sprint, 0.24f);
            Button(TouchControl.Crouch, 0.39f);
            Button(TouchControl.Interact, 0.54f);
            Button(TouchControl.Flashlight, 0.69f);
            Button(TouchControl.Inventory, 0.84f);
            var pause = Target(TouchControl.Pause, new Vector2(0.85f, 0.84f), new Vector2(0.98f, 0.98f), Surface);
            pauseLabel = Label("Pause", pause, Vector2.zero, Vector2.one);
            readout = Label("", safeRoot, new Vector2(0.03f, 0.83f), new Vector2(0.38f, 0.99f));
            readout.alignment = TextAnchor.MiddleLeft;
            RefreshSafeArea();
        }

        private void LateUpdate()
        {
            RefreshSafeArea();
            var presses = controller.Pressed;
            if (presses != InputPress.None)
            {
                tapCount++;
                lastPress = presses;
            }
            if ((presses & InputPress.Pause) != 0)
            {
                controller.SetPaused(!controller.IsPaused);
                lastLook = Vector2.zero;
                pauseLabel.text = controller.IsPaused ? "Resume" : "Pause";
            }
            var delta = controller.LookDelta;
            if (delta != Vector2.zero)
                lastLook = delta;
            knob.anchoredPosition = controller.Move * 48;
            readout.text = $"Move {controller.Move:F2}   Sprint {(controller.SprintHeld ? "held" : "released")}" +
                $"\nLook {delta:F1}   Last drag {lastLook:F1}   Tap {tapCount}: {lastPress}";
        }

        private void RefreshSafeArea()
        {
            var screen = new Vector2Int(Screen.width, Screen.height);
            var area = Screen.safeArea;
            if (screen.x <= 0 || screen.y <= 0 || (screen == previousSize && area == previousSafeArea))
                return;
            previousSize = screen;
            previousSafeArea = area;
            safeRoot.anchorMin = new Vector2(area.xMin / screen.x, area.yMin / screen.y);
            safeRoot.anchorMax = new Vector2(area.xMax / screen.x, area.yMax / screen.y);
        }

        private void Button(TouchControl control, float x)
        {
            var target = Target(control, new Vector2(x, 0.04f), new Vector2(x + 0.14f, 0.20f), Surface);
            Label(control.ToString(), target, Vector2.zero, Vector2.one);
        }

        private RectTransform Target(TouchControl control, Vector2 min, Vector2 max, Color color)
        {
            var rect = CreateRect(control.ToString(), safeRoot, min, max);
            rect.gameObject.AddComponent<Image>().color = color;
            rect.gameObject.AddComponent<MobileTouchTarget>().Bind(controller, control);
            return rect;
        }

        public Text Label(string value, Transform parent, Vector2 min, Vector2 max)
        {
            var label = CreateRect("Label", parent, min, max).gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = 20;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 12;
            label.resizeTextMaxSize = 20;
            label.alignment = TextAnchor.MiddleCenter;
            label.text = value;
            label.raycastTarget = false;
            return label;
        }

        public static RectTransform CreateRect(string name, Transform parent, Vector2 min, Vector2 max)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        public static void EnsureEventSystem(Transform parent)
        {
            if (FindFirstObjectByType<EventSystem>() != null)
                return;
            var input = new GameObject("Sandbox EventSystem", typeof(EventSystem));
            input.transform.SetParent(parent, false);
            input.AddComponent<InputSystemUIInputModule>();
        }
    }
}
