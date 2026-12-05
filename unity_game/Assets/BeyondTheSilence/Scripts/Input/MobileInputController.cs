using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace BeyondTheSilence.Input
{
    [Flags]
    public enum InputPress
    {
        None = 0,
        Crouch = 1 << 0,
        Interact = 1 << 1,
        Flashlight = 1 << 2,
        Inventory = 1 << 3,
        Pause = 1 << 4
    }

    [DefaultExecutionOrder(-100)]
    public sealed class MobileInputController : MonoBehaviour
    {
        private static readonly InputPress[] PressActions =
        {
            InputPress.Crouch, InputPress.Interact, InputPress.Flashlight, InputPress.Inventory, InputPress.Pause
        };

        private sealed class Capture
        {
            public int TouchId;
            public MobileTouchTarget Target;
            public Vector2 Position;
            public Vector2 Start;
            public double Started;
            public bool Dragging;
            public bool ControlsLook;
            public Collider Context;
        }

        private readonly Dictionary<Finger, Capture> captures = new();
        private readonly List<RaycastResult> hits = new();
        private readonly HashSet<InputAction> needsNeutral = new();
        private readonly Dictionary<InputPress, InputAction> desktopPresses = new();
        private PointerEventData pointer;
        private EventSystem raycastSystem;
        private Vector2 touchMove;
        private Vector2 pendingLook;
        private InputPress pendingPresses;
        private Vector2? pendingWorldTap;
        private Collider pendingContextTap;
        private const float TapSlop = 12f;
        private const double TapSeconds = .45;
        private bool touchSprint;
        private bool appPaused;
        private bool appFocused = true;
        private bool blockMouseLook = true;
        private InputActionMap desktop;
        private InputAction desktopMove;
        private InputAction desktopLook;
        private InputAction desktopSprint;

        public Vector2 Move { get; private set; }
        // Per-frame displacement in pixels at a reference safe-area height of 540.
        public Vector2 LookDelta { get; private set; }
        public bool SprintHeld { get; private set; }
        public InputPress Pressed { get; private set; }
        public bool IsPaused { get; private set; }
        public bool WorldTapsEnabled { get; set; }
        public Vector2? WorldTap { get; private set; }
        public Collider ContextTap { get; private set; }
        public Collider ContextSurface { get; set; }
        public bool Inspecting { get; private set; }
        public event Action<Vector2> WorldTapReleased;

        public void BindContextPrompt(GameObject prompt) =>
            prompt.AddComponent<MobileTouchTarget>().Bind(this, TouchControl.Context);

        public void SetInspection(bool inspecting)
        {
            Inspecting = inspecting;
            ClearInput();
        }

        private bool IsAvailable => isActiveAndEnabled && appFocused && !appPaused;

        public void ConfigureDesktop(InputActionAsset actions)
        {
            desktop?.Disable();
            desktop = actions == null ? null : actions.FindActionMap("Gameplay", true).Clone();
            desktopMove = desktop?.FindAction("Move", true);
            desktopLook = desktop?.FindAction("Look", true);
            desktopSprint = desktop?.FindAction("Sprint", true);
            desktopPresses.Clear();
            if (desktop != null)
            {
                foreach (var press in PressActions)
                    desktopPresses.Add(press, desktop.FindAction(press.ToString(), true));
                if (isActiveAndEnabled)
                    desktop.Enable();
            }
            ClearInput();
        }

        private float priorTimeScale;

        public void SetPaused(bool paused)
        {
            if (IsPaused == paused)
                return;
            if (paused)
                priorTimeScale = Time.timeScale;
            Time.timeScale = paused ? 0f : priorTimeScale;
            IsPaused = paused;
            ClearInput();
        }

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
            Touch.onFingerDown += FingerDown;
            Touch.onFingerMove += FingerMove;
            Touch.onFingerUp += FingerUp;
            InputSystem.onDeviceChange += DeviceChanged;
            desktop?.Enable();
            ClearInput();
        }

        private void OnDisable()
        {
            SetPaused(false);
            Touch.onFingerDown -= FingerDown;
            Touch.onFingerMove -= FingerMove;
            Touch.onFingerUp -= FingerUp;
            InputSystem.onDeviceChange -= DeviceChanged;
            EnhancedTouchSupport.Disable();
            desktop?.Disable();
            ClearInput();
        }

        private void OnApplicationFocus(bool focused)
        {
            appFocused = focused;
            ClearInput();
        }

        private void OnApplicationPause(bool paused)
        {
            appPaused = paused;
            ClearInput();
        }

        private void DeviceChanged(InputDevice device, InputDeviceChange change)
        {
            if (device is not Touchscreen && (desktop == null || device is not (Keyboard or Mouse)))
                return;
            if (change is InputDeviceChange.Removed or InputDeviceChange.Disconnected or
                InputDeviceChange.Disabled or InputDeviceChange.SoftReset or InputDeviceChange.HardReset)
                ClearInput();
        }

        private void ClearInput()
        {
            captures.Clear();
            touchMove = Move = Vector2.zero;
            pendingLook = LookDelta = Vector2.zero;
            pendingPresses = Pressed = InputPress.None;
            pendingWorldTap = WorldTap = null;
            pendingContextTap = ContextTap = null;
            touchSprint = SprintHeld = false;
            blockMouseLook = true;
            needsNeutral.Clear();
            if (desktop == null)
                return;
            needsNeutral.Add(desktopMove);
            needsNeutral.Add(desktopSprint);
            foreach (var action in desktopPresses.Values)
                needsNeutral.Add(action);
        }

        private void Update()
        {
            if (!IsAvailable)
                return;

            Move = touchMove;
            LookDelta = pendingLook;
            pendingLook = Vector2.zero;
            SprintHeld = touchSprint;
            Pressed = pendingPresses;
            pendingPresses = InputPress.None;
            WorldTap = pendingWorldTap;
            pendingWorldTap = null;
            ContextTap = pendingContextTap;
            pendingContextTap = null;

            if (desktop == null)
                return;

            foreach (var pair in desktopPresses)
            {
                var held = pair.Value.IsPressed();
                if (IsArmed(pair.Value, held) && (!IsPaused || pair.Key == InputPress.Pause) &&
                    (!Inspecting || pair.Key is InputPress.Interact or InputPress.Pause) &&
                    pair.Value.WasPressedThisFrame())
                    Pressed |= pair.Key;
            }

            var keys = desktopMove.ReadValue<Vector2>();
            var moveArmed = !needsNeutral.Contains(desktopMove) ||
                IsArmed(desktopMove, HasHeldMoveKey());
            var sprint = desktopSprint.IsPressed();
            var sprintArmed = IsArmed(desktopSprint, sprint);
            var rightMouse = Mouse.current?.rightButton.isPressed ?? false;
            if (!rightMouse)
                blockMouseLook = false;
            if (IsPaused || Inspecting)
                return;

            if (!HasCapture(TouchControl.Move) && moveArmed)
                Move = Vector2.ClampMagnitude(keys, 1);
            if (sprintArmed)
                SprintHeld |= sprint;
            if (!HasCapture(TouchControl.Look) && rightMouse && !blockMouseLook)
                LookDelta += ScaleLook(desktopLook.ReadValue<Vector2>());
        }

        private bool IsArmed(InputAction action, bool held)
        {
            if (!needsNeutral.Contains(action))
                return true;
            if (!held)
                needsNeutral.Remove(action);
            return false;
        }

        private bool HasHeldMoveKey()
        {
            foreach (var control in desktopMove.controls)
                if (control is ButtonControl { isPressed: true })
                    return true;
            return false;
        }

        private void FingerDown(Finger finger)
        {
            if (!IsAvailable)
                return;
            if (captures.TryGetValue(finger, out var previous))
                Release(finger, previous, canceled: true);

            var touch = finger.currentTouch;
            var target = HitTarget(touch.screenPosition);
            var control = target?.Control;
            bool openWorld = WorldTapsEnabled && target == null && hits.Count == 0 && !IsPaused && !Inspecting;
            if ((!openWorld && target == null) ||
                (target != null && HasCapture(target.Control) && !(WorldTapsEnabled && control == TouchControl.Look))
                || (IsPaused && target.Control != TouchControl.Pause)
                || (Inspecting && target.Control is not (TouchControl.Pause or TouchControl.Interact)))
                return;

            captures.Add(finger, new Capture { TouchId = touch.touchId, Target = target, Position = touch.screenPosition,
                Start = touch.screenPosition, Started = touch.time,
                ControlsLook = control == TouchControl.Look && !HasCapture(TouchControl.Look),
                Context = control == TouchControl.Context ? ContextSurface : null });
            if (target == null) return;
            if (target.Control == TouchControl.Move)
                touchMove = target.ReadJoystick(touch.screenPosition);
            if (target.Control == TouchControl.Sprint)
                touchSprint = true;
        }

        private void FingerMove(Finger finger)
        {
            var touch = finger.currentTouch;
            if (!captures.TryGetValue(finger, out var capture) || capture.TouchId != touch.touchId)
                return;

            if (capture.Target?.Control == TouchControl.Move)
                touchMove = capture.Target.ReadJoystick(touch.screenPosition);
            var control = capture.Target?.Control;
            if (capture.ControlsLook && (!WorldTapsEnabled || capture.Dragging))
                pendingLook += ScaleLook(touch.screenPosition - capture.Position);
            else if (!capture.Dragging && ScaleLook(touch.screenPosition - capture.Start).sqrMagnitude > TapSlop * TapSlop)
            {
                capture.Dragging = true;
                if (capture.ControlsLook)
                    pendingLook += ScaleLook(touch.screenPosition - capture.Start);
            }
            capture.Position = touch.screenPosition;
        }

        private void FingerUp(Finger finger)
        {
            var touch = finger.currentTouch;
            if (!captures.TryGetValue(finger, out var capture) || capture.TouchId != touch.touchId)
                return;

            var canceled = touch.phase != TouchPhase.Ended;
            Release(finger, capture, canceled);
            if (canceled) return;
            var end = HitTarget(touch.screenPosition);
            var press = capture.Target?.Press ?? InputPress.None;
            if (press != InputPress.None && end == capture.Target)
                pendingPresses |= press;
            else if (WorldTapsEnabled && !IsPaused && !Inspecting && !capture.Dragging
                && touch.time - capture.Started <= TapSeconds
                && ScaleLook(touch.screenPosition - capture.Start).sqrMagnitude <= TapSlop * TapSlop)
            {
                if (capture.Context != null && end == capture.Target && capture.Context == ContextSurface)
                    pendingContextTap = capture.Context;
                else if ((capture.Target == null || capture.Target.Control == TouchControl.Look)
                    && (end == null ? hits.Count == 0 : end.Control == TouchControl.Look))
                {
                    pendingWorldTap = touch.screenPosition;
                    WorldTapReleased?.Invoke(touch.screenPosition);
                }
            }
        }

        private void Release(Finger finger, Capture capture, bool canceled)
        {
            captures.Remove(finger);
            switch (capture.Target?.Control)
            {
                case TouchControl.Move:
                    touchMove = Move = Vector2.zero;
                    break;
                case TouchControl.Look when canceled && capture.ControlsLook:
                    pendingLook = LookDelta = Vector2.zero;
                    break;
                case TouchControl.Sprint:
                    touchSprint = SprintHeld = false;
                    break;
            }
        }

        internal void CancelTarget(MobileTouchTarget target)
        {
            // The look area may own more than one finger while world tapping is enabled.
            while (true)
            {
                Finger finger = null;
                Capture captured = null;
                foreach (var pair in captures)
                {
                    if (pair.Value.Target != target) continue;
                    finger = pair.Key;
                    captured = pair.Value;
                    break;
                }
                if (captured == null) break;
                Release(finger, captured, canceled: true);
            }
            pendingPresses &= ~target.Press;
            Pressed &= ~target.Press;
        }

        private bool HasCapture(TouchControl control)
        {
            foreach (var capture in captures.Values)
                if (capture.Target?.Control == control && (control != TouchControl.Look || capture.ControlsLook))
                    return true;
            return false;
        }

        private MobileTouchTarget HitTarget(Vector2 position)
        {
            hits.Clear();
            var system = EventSystem.current;
            if (system == null)
                return null;
            if (pointer == null || raycastSystem != system)
            {
                raycastSystem = system;
                pointer = new PointerEventData(system);
            }
            pointer.position = position;
            system.RaycastAll(pointer, hits);
            if (hits.Count == 0)
                return null;
            var target = hits[0].gameObject.GetComponentInParent<MobileTouchTarget>();
            return target != null && target.isActiveAndEnabled && target.Controller == this ? target : null;
        }

        private static Vector2 ScaleLook(Vector2 pixels) => pixels * (540f / Mathf.Max(1, Screen.safeArea.height));
    }
}
