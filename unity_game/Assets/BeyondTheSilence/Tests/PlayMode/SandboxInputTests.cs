using System.Collections;
using BeyondTheSilence.Input;
using BeyondTheSilence.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace BeyondTheSilence.Tests
{
    public sealed class SandboxInputTests
    {
        private MobileInputController controller;
        private Touchscreen touchscreen;
        private Keyboard keyboard;
        private Mouse mouse;
        private InputSettings previousSettings;

        [UnitySetUp]
        public IEnumerator LoadSandbox()
        {
            yield return SceneManager.LoadSceneAsync("Assets/BeyondTheSilence/Scenes/Sandbox.unity");
            controller = Object.FindFirstObjectByType<MobileInputController>();
            Assert.That(controller, Is.Not.Null, "Sandbox should create the mobile input test controls.");
            touchscreen = InputSystem.AddDevice<Touchscreen>();
            controller.SendMessage("OnApplicationFocus", true);
            Canvas.ForceUpdateCanvases();
            yield return null;
        }

        [TearDown]
        public void RemoveDevices()
        {
            if (touchscreen != null && touchscreen.added)
                InputSystem.RemoveDevice(touchscreen);
            if (keyboard != null && keyboard.added)
                InputSystem.RemoveDevice(keyboard);
            if (mouse != null && mouse.added)
                InputSystem.RemoveDevice(mouse);
            if (previousSettings != null)
            {
                var testSettings = InputSystem.settings;
                InputSystem.settings = previousSettings;
                Object.Destroy(testSettings);
                previousSettings = null;
            }
        }

        [UnityTest]
        public IEnumerator TouchMovementLookAndSprintAreIndependent()
        {
            var move = Center("Move");
            var look = Center("Look");
            var sprint = Center("Sprint");
            var motion = new Vector2(24, 12);
            SendTouch(10, TouchPhase.Began, move);
            SendTouch(20, TouchPhase.Began, look);
            SendTouch(30, TouchPhase.Began, sprint);
            yield return null;
            SendTouch(10, TouchPhase.Moved, move + Vector2.up * 28);
            SendTouch(20, TouchPhase.Moved, look + motion);
            yield return null;

            Assert.That(controller.Move.y, Is.Positive);
            Assert.That(controller.LookDelta.x, Is.Positive);
            Assert.That(controller.SprintHeld, Is.True);

            SendTouch(40, TouchPhase.Began, move);
            SendTouch(40, TouchPhase.Moved, move - Vector2.up * 32);
            SendTouch(40, TouchPhase.Ended, look);
            SendTouch(20, TouchPhase.Moved, look + motion * 2);
            SendTouch(20, TouchPhase.Canceled, look + motion * 2);
            SendTouch(30, TouchPhase.Ended, sprint);
            yield return null;
            Assert.That(controller.Move.y, Is.Positive, "Another finger cannot steal or release the joystick.");
            Assert.That(controller.LookDelta, Is.EqualTo(Vector2.zero));
            Assert.That(controller.SprintHeld, Is.False);

            SendTouch(10, TouchPhase.Ended, look);
            yield return null;
            Assert.That(controller.Move, Is.EqualTo(Vector2.zero), "Release outside must clear movement.");
        }

        [UnityTest]
        public IEnumerator ButtonsRespectTouchOwnershipAndCancellation()
        {
            var look = Target("Look");
            var cover = new GameObject("Blocking UI", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)cover.transform;
            rect.SetParent(look.parent, false);
            rect.anchorMin = look.anchorMin;
            rect.anchorMax = look.anchorMax;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Canvas.ForceUpdateCanvases();

            var covered = Center("Look");
            SendTouch(10, TouchPhase.Began, covered);
            SendTouch(10, TouchPhase.Moved, covered + Vector2.left * 40);
            SendTouch(10, TouchPhase.Ended, covered);
            yield return null;
            Assert.That(controller.LookDelta, Is.EqualTo(Vector2.zero));
            Object.Destroy(cover);
            yield return null;

            foreach (var action in new[] { InputPress.Crouch, InputPress.Interact, InputPress.Flashlight, InputPress.Inventory })
            {
                var point = Center(action.ToString());
                SendTouch(20, TouchPhase.Began, point);
                SendTouch(20, TouchPhase.Ended, point);
                yield return null;
                Assert.That(controller.Pressed, Is.EqualTo(action));
                yield return null;
                Assert.That(controller.Pressed, Is.EqualTo(InputPress.None), "A tap is a one-frame pulse.");
            }

            SendTouch(21, TouchPhase.Began, Center("Interact"));
            SendTouch(21, TouchPhase.Canceled, Center("Interact"));
            SendTouch(22, TouchPhase.Began, Center("Interact"));
            SendTouch(22, TouchPhase.Ended, Center("Look"));
            yield return null;
            Assert.That(controller.Pressed, Is.EqualTo(InputPress.None));
        }

        [UnityTest]
        public IEnumerator PauseAndBackgroundRequireNewTouches()
        {
            var move = Center("Move") + Vector2.up * 20;
            var sprint = Center("Sprint");
            var pause = Center("Pause");
            SendTouch(10, TouchPhase.Began, move);
            SendTouch(20, TouchPhase.Began, sprint);
            yield return null;
            Assert.That(controller.Move.y, Is.Positive);
            Assert.That(controller.SprintHeld, Is.True);

            SendTouch(30, TouchPhase.Began, pause);
            SendTouch(30, TouchPhase.Ended, pause);
            yield return null;
            yield return null;
            Assert.That(controller.IsPaused, Is.True);
            Assert.That(controller.Move, Is.EqualTo(Vector2.zero));
            Assert.That(controller.SprintHeld, Is.False);

            var rig = Camera.main.GetComponent<FirstPersonCamera>();
            bool originalMotion = rig.ReducedMotion;
            bool saved = PlayerPrefs.HasKey("bts.reducedMotion");
            try
            {
                var settings = Center("Pause options/Reduced motion");
                SendTouch(31, TouchPhase.Began, settings);
                yield return null;
                SendTouch(31, TouchPhase.Ended, settings);
                yield return null;
                yield return null;
                Assert.That(rig.ReducedMotion, Is.EqualTo(!originalMotion));
                Assert.That(controller.IsPaused, Is.True);
            }
            finally
            {
                rig.SetReducedMotion(originalMotion);
                if (!saved)
                {
                    PlayerPrefs.DeleteKey("bts.reducedMotion");
                    PlayerPrefs.Save();
                }
            }

            SendTouch(40, TouchPhase.Began, pause);
            SendTouch(40, TouchPhase.Ended, pause);
            yield return null;
            yield return null;
            Assert.That(controller.IsPaused, Is.False);
            SendTouch(10, TouchPhase.Moved, move + Vector2.up * 10);
            yield return null;
            Assert.That(controller.Move, Is.EqualTo(Vector2.zero));

            SendTouch(10, TouchPhase.Ended, move);
            SendTouch(20, TouchPhase.Ended, sprint);
            SendTouch(50, TouchPhase.Began, move);
            yield return null;
            Assert.That(controller.Move.y, Is.Positive);
            controller.SendMessage("OnApplicationPause", true);
            Assert.That(controller.Move, Is.EqualTo(Vector2.zero));
            controller.SendMessage("OnApplicationPause", false);
            SendTouch(50, TouchPhase.Moved, move + Vector2.up * 12);
            yield return null;
            Assert.That(controller.Move, Is.EqualTo(Vector2.zero));
        }

        [UnityTest]
        public IEnumerator KeyboardAndMouseWorkAndRearmAfterFocusLoss()
        {
            // Batch runs have no focused Game view to route synthetic keyboard and mouse input.
            previousSettings = InputSystem.settings;
            var settings = Object.Instantiate(previousSettings);
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings = settings;
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            yield return null;

            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W, Key.LeftShift, Key.E));
            InputSystem.QueueStateEvent(mouse, new MouseState { delta = new Vector2(32, -8) }.WithButton(MouseButton.Right));
            yield return null;
            Assert.That(keyboard.wKey.isPressed, Is.True, "The synthetic keyboard event must reach Play Mode.");
            Assert.That(controller.Move, Is.EqualTo(Vector2.up));
            Assert.That(controller.SprintHeld, Is.True);
            Assert.That(controller.Pressed, Is.EqualTo(InputPress.Interact));
            Assert.That(controller.LookDelta.x, Is.Positive);
            var player = Object.FindFirstObjectByType<PlayerController>();
            Assert.That(Mathf.DeltaAngle(0, player.transform.eulerAngles.y), Is.Positive);

            var heading = player.transform.rotation;
            controller.SendMessage("OnApplicationFocus", false);
            Assert.That(controller.Move, Is.EqualTo(Vector2.zero));
            Assert.That(controller.LookDelta, Is.EqualTo(Vector2.zero));
            Assert.That(controller.SprintHeld, Is.False);
            controller.SendMessage("OnApplicationFocus", true);
            yield return null;
            Assert.That(controller.Move, Is.EqualTo(Vector2.zero));
            Assert.That(controller.SprintHeld, Is.False);
            Assert.That(Quaternion.Angle(player.transform.rotation, heading), Is.LessThan(0.01f));

            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            InputSystem.QueueStateEvent(mouse, new MouseState());
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.A, Key.F));
            yield return null;
            Assert.That(controller.Move, Is.EqualTo(Vector2.left));
            Assert.That(controller.Pressed, Is.EqualTo(InputPress.Flashlight));
        }

        [UnityTest]
        public IEnumerator FirstPersonCameraCompletesAFullTurnAndClampsPitch()
        {
            var view = Camera.main;
            Assert.That(view, Is.Not.Null);
            var rig = view.GetComponent<FirstPersonCamera>();
            Assert.That(rig, Is.Not.Null);
            var player = rig.transform.parent;
            Assert.That(player.GetComponent<PlayerController>(), Is.Not.Null);
            var listenerCount = 0;
            foreach (var listener in Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
                if (listener.isActiveAndEnabled)
                    listenerCount++;
            Assert.That(listenerCount, Is.EqualTo(1));
            Assert.That(view.GetComponent<AudioListener>().isActiveAndEnabled, Is.True);

            Assert.That(view.fieldOfView, Is.EqualTo(65f));
            Assert.That(rig.HeadBob, Is.False);
            rig.FieldOfView = 72;
            rig.Sensitivity = 0.5f;
            Assert.That(view.fieldOfView, Is.EqualTo(72f));

            var previousYaw = player.eulerAngles.y;
            var totalYaw = 0f;
            for (var index = 0; index < 12; index++)
            {
                yield return DragLook(100 + index, Vector2.right * 60);
                var yaw = player.eulerAngles.y;
                totalYaw += Mathf.DeltaAngle(previousYaw, yaw);
                previousYaw = yaw;
            }
            Assert.That(totalYaw, Is.EqualTo(360f).Within(0.1f));

            yield return DragLook(130, Vector2.up * 400);
            Assert.That(Mathf.DeltaAngle(0f, view.transform.localEulerAngles.x), Is.EqualTo(-80f).Within(0.01f));
            yield return DragLook(131, Vector2.down * 400);
            Assert.That(Mathf.DeltaAngle(0f, view.transform.localEulerAngles.x), Is.EqualTo(80f).Within(0.01f));
            yield return DragLook(132, Vector2.up * 20);
            Assert.That(Mathf.DeltaAngle(0f, view.transform.localEulerAngles.x), Is.EqualTo(70f).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator FirstPersonMovementAndLookClearOnReleasePauseAndBackground()
        {
            var view = Camera.main.transform;
            var player = view.parent;
            var look = Center("Look");
            var move = Center("Move");
            var pause = Center("Pause");
            var lookStep = Vector2.right * 40 * Screen.safeArea.height / 540f;
            var safe = Target("Look").parent as RectTransform;
            Assert.That(safe.anchorMin.x, Is.EqualTo(Screen.safeArea.xMin / Screen.width).Within(0.001f));
            Assert.That(safe.anchorMin.y, Is.EqualTo(Screen.safeArea.yMin / Screen.height).Within(0.001f));
            Assert.That(safe.anchorMax.x, Is.EqualTo(Screen.safeArea.xMax / Screen.width).Within(0.001f));
            Assert.That(safe.anchorMax.y, Is.EqualTo(Screen.safeArea.yMax / Screen.height).Within(0.001f));

            var start = player.position;
            SendTouch(10, TouchPhase.Began, move);
            SendTouch(20, TouchPhase.Began, look);
            yield return null;
            SendTouch(10, TouchPhase.Moved, move + Vector2.up * 28);
            SendTouch(20, TouchPhase.Moved, look + lookStep);
            yield return null;
            yield return null;
            Assert.That(Mathf.DeltaAngle(0, player.eulerAngles.y), Is.EqualTo(14f).Within(0.1f));
            Assert.That(player.position.x, Is.GreaterThan(start.x), "Movement should follow the newly turned heading.");
            Assert.That(player.position.z, Is.GreaterThan(start.z));

            SendTouch(10, TouchPhase.Ended, move);
            SendTouch(20, TouchPhase.Ended, look + lookStep);
            yield return null;
            var released = player.position;
            var heading = player.rotation;
            yield return null;
            Assert.That(player.position.z, Is.EqualTo(released.z).Within(0.001f));
            Assert.That(Quaternion.Angle(heading, player.rotation), Is.LessThan(0.01f));

            SendTouch(30, TouchPhase.Began, look);
            yield return null;
            SendTouch(30, TouchPhase.Moved, look + lookStep);
            SendTouch(40, TouchPhase.Began, pause);
            SendTouch(40, TouchPhase.Ended, pause);
            yield return null;
            yield return null;
            Assert.That(controller.IsPaused, Is.True);
            Assert.That(Quaternion.Angle(heading, player.rotation), Is.LessThan(0.01f));
            SendTouch(41, TouchPhase.Began, pause);
            SendTouch(41, TouchPhase.Ended, pause);
            yield return null;
            yield return null;
            Assert.That(controller.IsPaused, Is.False);

            SendTouch(50, TouchPhase.Began, look);
            yield return null;
            controller.SendMessage("OnApplicationPause", true);
            SendTouch(50, TouchPhase.Moved, look + lookStep);
            yield return null;
            controller.SendMessage("OnApplicationPause", false);
            SendTouch(50, TouchPhase.Moved, look + lookStep * 2);
            yield return null;
            Assert.That(Quaternion.Angle(heading, player.rotation), Is.LessThan(0.01f));
            SendTouch(50, TouchPhase.Ended, look);
            yield return DragLook(51, Vector2.right * 40);
            Assert.That(Quaternion.Angle(heading, player.rotation), Is.GreaterThan(10f));
        }

        private IEnumerator DragLook(int id, Vector2 referencePixels)
        {
            var look = Center("Look");
            var end = look + referencePixels * Screen.safeArea.height / 540f;
            SendTouch(id, TouchPhase.Began, look);
            yield return null;
            SendTouch(id, TouchPhase.Moved, end);
            yield return null;
            SendTouch(id, TouchPhase.Ended, end);
            yield return null;
        }

        private void SendTouch(int id, TouchPhase phase, Vector2 position) =>
            InputSystem.QueueStateEvent(touchscreen, new TouchState { touchId = id, phase = phase, position = position });

        private RectTransform Target(string name) =>
            (RectTransform)controller.transform.Find("Input Test Canvas/Safe Area/" + name);

        private Vector2 Center(string name)
        {
            var target = Target(name);
            return RectTransformUtility.WorldToScreenPoint(null, target.TransformPoint(target.rect.center));
        }
    }
}
