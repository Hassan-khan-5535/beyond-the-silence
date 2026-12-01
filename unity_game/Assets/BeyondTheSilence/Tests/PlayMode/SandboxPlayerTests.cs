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
