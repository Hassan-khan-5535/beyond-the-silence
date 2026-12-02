using System.Collections;
using System.Collections.Generic;
using BeyondTheSilence.Input;
using BeyondTheSilence.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace BeyondTheSilence.Tests
{
    public sealed class SandboxPlayerTests
    {
        private Keyboard keyboard;
        private InputSettings previousSettings;
        private float previousCaptureDeltaTime;
        private PlayerController player;
        private CharacterController capsule;
        private MobileInputController input;

        [UnitySetUp]
        public IEnumerator LoadSandbox()
        {
            previousCaptureDeltaTime = Time.captureDeltaTime;
            Time.captureDeltaTime = 1f / 60f;
            previousSettings = InputSystem.settings;
            var testSettings = Object.Instantiate(previousSettings);
            testSettings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            testSettings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings = testSettings;
            keyboard = InputSystem.AddDevice<Keyboard>();

            yield return SceneManager.LoadSceneAsync("Assets/BeyondTheSilence/Scenes/Sandbox.unity");
            player = Object.FindFirstObjectByType<PlayerController>();
            input = Object.FindFirstObjectByType<MobileInputController>();
            Assert.That(player, Is.Not.Null);
            Assert.That(input, Is.Not.Null);
            capsule = player.GetComponent<CharacterController>();
            input.SendMessage("OnApplicationFocus", true);
            yield return Frames(12);
        }

        [TearDown]
        public void RestoreTestSettings()
        {
            if (keyboard != null && keyboard.added)
                InputSystem.RemoveDevice(keyboard);
            if (previousSettings != null)
            {
                var testSettings = InputSystem.settings;
                InputSystem.settings = previousSettings;
                Object.Destroy(testSettings);
                previousSettings = null;
            }
            Time.captureDeltaTime = previousCaptureDeltaTime;
        }

        [UnityTest]
        public IEnumerator WalkSprintAndCrouchUseTheSharedActionsAndPublishSteps()
        {
            var footsteps = new List<PlayerStep>();
            var noise = new List<PlayerStep>();
            player.Footstep += footsteps.Add;
            player.MovementNoise += noise.Add;

            var start = player.transform.position.z;
            Keys(Key.W);
            yield return Frames(30);
            var walked = player.transform.position.z;
            Assert.That(walked - start, Is.EqualTo(player.Settings.WalkSpeed * 0.5f).Within(0.12f));

            Keys(Key.W, Key.LeftShift);
            yield return Frames(30);
            var sprinted = player.transform.position.z;
            Assert.That(sprinted - walked, Is.EqualTo(player.Settings.SprintSpeed * 0.5f).Within(0.12f));

            Keys(Key.LeftCtrl);
            yield return Frames(18);
            Assert.That(player.IsCrouched, Is.True);
            var beforeCrouchWalk = player.transform.position.z;
            Keys(Key.W, Key.LeftShift);
            yield return Frames(55);
            Assert.That(player.transform.position.z - beforeCrouchWalk,
                Is.EqualTo(player.Settings.CrouchSpeed * 55f / 60f).Within(0.12f));

            Assert.That(footsteps.Exists(step => step.Gait == PlayerGait.Walk), Is.True);
            Assert.That(footsteps.Exists(step => step.Gait == PlayerGait.Sprint), Is.True);
            Assert.That(footsteps.Exists(step => step.Gait == PlayerGait.Crouch), Is.True);
            Assert.That(noise, Has.Count.EqualTo(footsteps.Count));
            for (var index = 0; index < noise.Count; index++)
            {
                Assert.That(noise[index].Position, Is.EqualTo(footsteps[index].Position));
                Assert.That(noise[index].Gait, Is.EqualTo(footsteps[index].Gait));
            }
            Assert.That(noise.Find(step => step.Gait == PlayerGait.Crouch).NoiseStrength,
                Is.LessThan(noise.Find(step => step.Gait == PlayerGait.Sprint).NoiseStrength));
        }

        [UnityTest]
        public IEnumerator SprintStopsAtWallAndBlockedMovementEmitsNoSteps()
        {
            yield return PlacePlayer(new Vector3(0, 0.1f, 0));
            var steps = 0;
            player.Footstep += _ => steps++;
            Keys(Key.W, Key.LeftShift);
            yield return Frames(40);
            var stopped = player.transform.position;
            var wall = GameObject.Find("Wall").GetComponent<Collider>().bounds;
            Assert.That(stopped.z, Is.GreaterThan(1.2f));
            Assert.That(stopped.z + capsule.radius, Is.LessThanOrEqualTo(wall.min.z + capsule.skinWidth));
            var lastStep = steps;
            yield return Frames(60);
            Assert.That(Vector3.Distance(stopped, player.transform.position), Is.LessThan(0.005f));
            Assert.That(steps, Is.EqualTo(lastStep));
        }

        [UnityTest]
        public IEnumerator WalkableSlopeAndStairsClimbButSteepRampDoesNot()
        {
            yield return PlacePlayer(new Vector3(-5, 0.1f, -2.5f));
            Keys(Key.W);
            yield return Frames(125);
            var top = player.transform.position;
            Assert.That(top.z, Is.GreaterThan(3.05f), $"Stopped before the ramp landing at {top}.");
            Assert.That(top.y, Is.InRange(1.3f, 1.5f));
            Keys(Key.S);
            yield return Frames(130);
            Assert.That(player.transform.position.y, Is.InRange(-0.02f, 0.12f));

            yield return PlacePlayer(new Vector3(-8, 0.1f, -2.4f));
            Keys(Key.W);
            yield return Frames(85);
            var steep = player.transform.position;
            Assert.That(steep.y, Is.LessThan(0.3f), $"Player climbed the steep ramp to {steep}.");
            Assert.That(steep.z, Is.LessThan(0f));

            yield return PlacePlayer(new Vector3(3.5f, 0.1f, -2.4f));
            Keys(Key.W);
            yield return Frames(75);
            var stairs = player.transform.position;
            Assert.That(stairs.z, Is.GreaterThan(0.75f), $"Stopped before the top stair at {stairs}.");
            Assert.That(stairs.y, Is.InRange(0.65f, 0.8f));
        }

        [UnityTest]
        public IEnumerator CrouchKeepsFeetFixedAndStandingRequiresClearance()
        {
            yield return PlacePlayer(new Vector3(7, 0.1f, -2.6f));
            Keys(Key.W);
            yield return Frames(45);
            var entry = player.transform.position;
            var ceiling = GameObject.Find("Low Ceiling").GetComponent<Collider>().bounds;
            Assert.That(entry.z + capsule.radius, Is.LessThanOrEqualTo(ceiling.min.z + capsule.skinWidth));

            Keys(Key.LeftCtrl);
            yield return Frames(3);
            Assert.That(player.CurrentHeight, Is.InRange(player.Settings.CrouchingHeight + 0.05f,
                player.Settings.StandingHeight - 0.05f));
            Assert.That(player.transform.position.y, Is.EqualTo(entry.y).Within(0.02f));
            Assert.That(capsule.center.y, Is.EqualTo(player.CurrentHeight * 0.5f).Within(0.001f));
            Keys(Key.W);
            yield return Frames(72);
            Assert.That(player.transform.position.z, Is.GreaterThan(ceiling.min.z + 0.5f));

            Keys(Key.LeftCtrl);
            yield return Frames(20);
            Assert.That(player.CurrentHeight, Is.EqualTo(player.Settings.CrouchingHeight).Within(0.002f));
            Assert.That(player.transform.position.y + player.CurrentHeight, Is.LessThan(ceiling.min.y));

            Keys(Key.S);
            yield return Frames(92);
            Assert.That(player.IsCrouched, Is.True, "Leaving the ceiling should require a fresh stand press.");
            Keys(Key.LeftCtrl);
            yield return Frames(20);
            Assert.That(player.CurrentHeight, Is.EqualTo(player.Settings.StandingHeight).Within(0.002f));
        }

        [UnityTest]
        public IEnumerator CameraFollowsCapsuleHeightAndOptionalBobSettlesAtRest()
        {
            var view = Camera.main.transform;
            var rig = view.GetComponent<FirstPersonCamera>();
            var standingEye = view.localPosition.y;
            Keys(Key.LeftCtrl);
            yield return Frames(3);
            Assert.That(view.localPosition.y, Is.LessThan(standingEye));
            Assert.That(standingEye - view.localPosition.y,
                Is.EqualTo(player.Settings.StandingHeight - player.CurrentHeight).Within(0.001f));
            yield return Frames(16);
            var crouchedEye = view.localPosition.y;
            Keys(Key.W);
            yield return Frames(12);
            Assert.That(view.localPosition.y, Is.EqualTo(crouchedEye).Within(0.001f), "Bob is disabled by default.");

            rig.HeadBob = true;
            var peak = 0f;
            for (var frame = 0; frame < 45; frame++)
            {
                yield return null;
                peak = Mathf.Max(peak, Mathf.Abs(view.localPosition.y - crouchedEye));
            }
            Assert.That(peak, Is.InRange(0.005f, 0.019f));
            Keys();
            yield return Frames(14);
            Assert.That(view.localPosition.y, Is.EqualTo(crouchedEye).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator PauseFreezesMovementGravityAndCrouchUntilResume()
        {
            yield return PlacePlayer(new Vector3(0, 3, -5), settleFrames: 0);
            Keys(Key.W, Key.LeftCtrl);
            yield return Frames(4);
            Assert.That(player.CurrentHeight, Is.GreaterThan(player.Settings.CrouchingHeight));
            Keys(Key.W, Key.Escape);
            yield return Frames(2);
            Assert.That(input.IsPaused, Is.True);
            var pausedPosition = player.transform.position;
            var pausedHeight = player.CurrentHeight;
            Keys(Key.W, Key.LeftCtrl, Key.LeftShift);
            yield return Frames(36);
            Assert.That(player.transform.position, Is.EqualTo(pausedPosition));
            Assert.That(player.CurrentHeight, Is.EqualTo(pausedHeight));

            Keys(Key.Escape);
            yield return Frames(46);
            Assert.That(input.IsPaused, Is.False);
            Assert.That(player.transform.position.y, Is.LessThan(pausedPosition.y - 1f));
            Assert.That(player.transform.position.z, Is.EqualTo(pausedPosition.z).Within(0.01f));
            Assert.That(player.IsGrounded, Is.True);
        }

        [UnityTest]
        public IEnumerator ServiceBenchInteractionsRetainItemsAndKeepBothPassagesOpen()
        {
            var interaction = Camera.main.GetComponent<PlayerInteraction>();
            var door = GameObject.Find("Service Shutter").GetComponent<SlidingDoor>();
            yield return AimAt(door.gameObject);
            Assert.That(interaction.Hint, Does.Contain("Locked"));
            yield return Tap(Key.E);
            Assert.That(door.IsOpen, Is.False);

            var key = GameObject.Find("Service Key");
            yield return AimAt(key);
            Assert.That(interaction.Hint, Is.EqualTo("Collect Service key"));
            yield return Tap(Key.E);
            yield return Tap(Key.E);
            Assert.That(key.activeSelf, Is.False);
            Assert.That(interaction.Inventory.Count, Is.EqualTo(1));
            yield return AimAt(GameObject.Find("Spare Fuse"));
            yield return Tap(Key.E);
            Assert.That(interaction.Inventory.Contains("sandbox.spare-fuse"), Is.True);
            Assert.That(interaction.Inventory.Collect("sandbox.spare-fuse", "Duplicate"), Is.False);

            var lever = GameObject.Find("Service Switch").GetComponent<InteractionSwitch>();
            yield return AimAt(lever.gameObject);
            yield return Tap(Key.Tab);
            var panel = GameObject.Find("Quest panel").GetComponentInChildren<UnityEngine.UI.Text>();
            Assert.That(panel.text, Does.Contain("Service key").And.Contain("Spare fuse"));
            yield return Tap(Key.E);
            Assert.That(lever.IsOn, Is.False);
            yield return Tap(Key.Tab);
            yield return Tap(Key.E);
            yield return Tap(Key.E);
            Assert.That(lever.IsOn, Is.True);

            yield return AimAt(GameObject.Find("Maintenance Note"));
            yield return Tap(Key.E);
            Assert.That(panel.text, Does.Contain("Keep the spare fuse"));
            yield return Tap(Key.E);
            Assert.That(panel.gameObject.activeInHierarchy, Is.False);

            foreach (var shutter in new[] { door, GameObject.Find("Unlocked Shutter").GetComponent<SlidingDoor>() })
            {
                yield return AimAt(shutter.gameObject);
                Assert.That(interaction.Hint, Is.EqualTo("Open door"));
                yield return Tap(Key.E);
                yield return Tap(Key.E);
                Assert.That(shutter.IsOpen, Is.True);
                var plane = shutter.transform.position.z;
                Keys(Key.W);
                yield return Frames(85);
                Assert.That(player.transform.position.z, Is.GreaterThan(plane + capsule.radius));
                Keys(Key.S);
                yield return Frames(85);
                Assert.That(player.transform.position.z, Is.LessThan(plane - capsule.radius));
                Keys();
            }
            yield return Tap(Key.Escape);
            yield return Tap(Key.Escape);
            Assert.That(interaction.Inventory.Contains("sandbox.service-key"), Is.True);
            Assert.That(interaction.Inventory.Contains("sandbox.spare-fuse"), Is.True);
            Assert.That(interaction.Inventory.Count, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator OutOfReachObstructedAndPausedPickupsStayInPlace()
        {
            var key = GameObject.Find("Service Key");
            var interaction = Camera.main.GetComponent<PlayerInteraction>();
            yield return AimAt(key, 4);
            yield return Tap(Key.E);
            Assert.That(interaction.Hint, Is.Null);
            Assert.That(key.activeSelf, Is.True);

            yield return AimAt(key);
            Assert.That(interaction.Hint, Does.Contain("Service key"));
            var blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.transform.position = Vector3.Lerp(Camera.main.transform.position, key.transform.position, .55f);
            blocker.transform.localScale = Vector3.one * .35f;
            Physics.SyncTransforms();
            yield return Tap(Key.E);
            Assert.That(interaction.Hint, Is.Null);
            Assert.That(key.activeSelf, Is.True);
            Object.Destroy(blocker);
            yield return null;
            yield return Tap(Key.Escape);
            yield return Tap(Key.E);
            Assert.That(key.activeSelf, Is.True);
            yield return Tap(Key.Escape);
            yield return Tap(Key.E);
            Assert.That(interaction.Inventory.Count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator FlashlightDrainsToReserveAndAcceptsOneReplacement()
        {
            var lamp = Camera.main.GetComponent<CameraFlashlight>();
            var beam = lamp.GetComponent<Light>();
            Assert.That(Camera.main.GetComponentsInChildren<Light>(true), Has.Length.EqualTo(1));
            Assert.That(beam.type, Is.EqualTo(LightType.Spot));
            var battery = GameObject.Find("Replacement Battery");
            yield return AimAt(battery);
            yield return Tap(Key.E);
            Assert.That(battery.activeSelf, Is.True, "A full battery leaves the spare available.");
            yield return Tap(Key.F);
            Assert.That(lamp.IsOn, Is.True);
            Assert.That(lamp.Charge, Is.LessThan(1f));
            yield return Tap(Key.F);
            float offCharge = lamp.Charge;
            yield return Frames(5);
            Assert.That(lamp.Charge, Is.EqualTo(offCharge));
            yield return Tap(Key.F);
            Time.captureDeltaTime = .25f;
            yield return Frames(490);
            Assert.That(lamp.Charge, Is.Zero);
            Assert.That(beam.enabled && beam.intensity > 0 && beam.range > 2.5f, Is.True);
            var status = GameObject.Find("Survival status").GetComponent<UnityEngine.UI.Text>();
            Assert.That(status.text, Does.Contain("Battery Reserve"));
            yield return Tap(Key.F);
            yield return Tap(Key.F);
            Assert.That(beam.enabled, Is.True);
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                yield return AimAt(GameObject.Find("Service Shutter"));
                yield return Tap(Key.F);
                float dark = SampleAimBrightness();
                yield return Tap(Key.F);
                float reserve = SampleAimBrightness();
                Assert.That(reserve, Is.GreaterThan(dark + .015f), "Reserve should visibly illuminate the shutter.");
                Debug.Log($"Reserve beam shutter brightness: off {dark:F3}, on {reserve:F3}");
                yield return AimAt(battery);
            }
            yield return Tap(Key.E);
            Assert.That(battery.activeSelf, Is.False);
            Assert.That(lamp.Charge, Is.GreaterThan(.98f));
            Assert.That(beam.range, Is.EqualTo(12f));
            Assert.That(status.text, Does.Contain("%"));
        }

        [UnityTest]
        public IEnumerator ExhaustionLimitsSpeedUntilRecoveryAndDamageEmitsOneDeath()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.position = new Vector3(30f, -.5f, 30f);
            floor.transform.localScale = new Vector3(5f, 1f, 80f);
            yield return PlacePlayer(new Vector3(30f, .08f, 0f));
            Time.captureDeltaTime = 1f / 30f;
            var vitals = player.GetComponent<PlayerVitals>();
            Keys(Key.W, Key.LeftShift);
            yield return Frames(156);
            Assert.That(vitals.Exhausted, Is.True);
            Assert.That(vitals.Stamina, Is.InRange(0f, 5f));
            float z = player.transform.position.z;
            yield return Frames(15);
            Assert.That(player.transform.position.z - z, Is.EqualTo(player.Settings.WalkSpeed * .5f).Within(.1f));
            Keys();
            yield return Frames(260);
            Assert.That(vitals.Stamina, Is.EqualTo(100f));
            Assert.That(vitals.Exhausted, Is.False);
            Keys(Key.W, Key.LeftShift);
            yield return Frames(3);
            z = player.transform.position.z;
            yield return Frames(15);
            Assert.That(player.transform.position.z - z, Is.EqualTo(player.Settings.SprintSpeed * .5f).Within(.1f));
            int deaths = 0;
            vitals.Died += () => deaths++;
            vitals.ApplyDamage(-5f);
            Assert.That(vitals.Health, Is.EqualTo(100f));
            vitals.ApplyDamage(25f);
            Assert.That(vitals.Health, Is.EqualTo(75f));
            vitals.ApplyDamage(200f);
            vitals.ApplyDamage(10f);
            Assert.That(vitals.Health, Is.Zero);
            Assert.That(deaths, Is.EqualTo(1));
            z = player.transform.position.z;
            yield return Frames(6);
            Assert.That(player.transform.position.z, Is.EqualTo(z));
            Assert.That(GameObject.Find("Survival status").GetComponent<UnityEngine.UI.Text>().text, Does.Contain("You died"));
        }

        [UnityTest]
        public IEnumerator PauseStopsSimulationAndKeepsSettingsAndMenuInsideSafeArea()
        {
            var battery = GameObject.Find("Replacement Battery");
            yield return AimAt(battery);
            yield return Tap(Key.F);
            Keys(Key.Escape, Key.E, Key.F, Key.Tab);
            yield return Frames(3);
            Assert.That(Time.timeScale, Is.Zero);
            var lamp = Camera.main.GetComponent<CameraFlashlight>();
            float charge = lamp.Charge;
            var vitals = player.GetComponent<PlayerVitals>();
            vitals.ApplyDamage(20f);
            yield return Frames(8);
            Assert.That(vitals.Health, Is.EqualTo(100f));
            Assert.That(lamp.IsOn, Is.True);
            Assert.That(lamp.Charge, Is.EqualTo(charge));
            Assert.That(battery.activeSelf, Is.True);
            Assert.That(Camera.main.GetComponent<PlayerInteraction>().InventoryOpen, Is.False);
            var safe = input.GetComponent<SandboxInputDemo>().SafeArea;
            Canvas.ForceUpdateCanvases();
            foreach (string path in new[] { "Survival status", "Inventory", "Pause", "Flashlight",
                "Pause options/Reduced motion", "Pause options/Return to menu" })
            {
                var corners = new Vector3[4];
                ((RectTransform)safe.Find(path)).GetWorldCorners(corners);
                foreach (var corner in corners)
                {
                    Vector2 point = safe.InverseTransformPoint(corner);
                    Assert.That(point.x, Is.InRange(safe.rect.xMin - 1, safe.rect.xMax + 1), path);
                    Assert.That(point.y, Is.InRange(safe.rect.yMin - 1, safe.rect.yMax + 1), path);
                }
            }
            var rig = Camera.main.GetComponent<FirstPersonCamera>();
            bool previous = rig.ReducedMotion;
            bool hadPref = PlayerPrefs.HasKey("bts.reducedMotion");
            try
            {
                safe.Find("Pause options/Reduced motion").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                Assert.That(rig.ReducedMotion, Is.EqualTo(!previous));
                Assert.That(PlayerPrefs.GetInt("bts.reducedMotion"), Is.EqualTo(previous ? 0 : 1));
            }
            finally
            {
                rig.SetReducedMotion(previous);
                if (!hadPref)
                {
                    PlayerPrefs.DeleteKey("bts.reducedMotion");
                    PlayerPrefs.Save();
                }
            }
            int requests = 0;
            input.GetComponent<SandboxInteractionHud>().ReturnToMenuRequested += () => requests++;
            yield return null;
            var menu = safe.Find("Pause options/Return to menu").GetComponent<UnityEngine.UI.Button>();
            Assert.That(menu.interactable, Is.True);
            menu.onClick.Invoke();
            Assert.That(requests, Is.EqualTo(1));
            Keys(Key.E);
            yield return Frames(2);
            Keys(Key.Escape, Key.E);
            yield return Frames(3);
            Assert.That(input.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(battery.activeSelf, Is.True, "Held Interact must rearm after resume.");
            Assert.That(lamp.Charge, Is.LessThan(charge));
            Keys();
            yield return Frames(2);
            yield return Tap(Key.E);
            Assert.That(battery.activeSelf, Is.False);
        }

        private static float SampleAimBrightness()
        {
            var camera = Camera.main;
            var previousTarget = camera.targetTexture;
            var previousActive = RenderTexture.active;
            var target = RenderTexture.GetTemporary(64, 64, 24);
            var sample = new Texture2D(1, 1, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                sample.ReadPixels(new Rect(32, 32, 1, 1), 0, 0);
                return sample.GetPixel(0, 0).grayscale;
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(sample);
            }
        }

        private IEnumerator AimAt(GameObject target, float distance = 1.6f)
        {
            var position = target.transform.position;
            yield return PlacePlayer(new Vector3(position.x, .08f, position.z - distance));
            player.transform.rotation = Quaternion.identity;
            Camera.main.transform.LookAt(position);
            yield return Frames(2);
        }

        private IEnumerator Tap(Key key)
        {
            Keys(key);
            yield return Frames(2);
            Keys();
            yield return Frames(2);
        }

        private IEnumerator PlacePlayer(Vector3 position, int settleFrames = 12)
        {
            Keys();
            yield return null;
            capsule.enabled = false;
            player.transform.position = position;
            capsule.enabled = true;
            Physics.SyncTransforms();
            yield return Frames(settleFrames);
        }

        private void Keys(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

        private static IEnumerator Frames(int count)
        {
            for (var index = 0; index < count; index++)
                yield return null;
        }
    }
}
