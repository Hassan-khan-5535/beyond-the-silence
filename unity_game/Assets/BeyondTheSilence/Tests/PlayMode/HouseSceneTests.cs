using System.Collections;
using BeyondTheSilence.Input;
using BeyondTheSilence.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace BeyondTheSilence.Tests
{
    public sealed class HouseSceneTests
    {
        private Keyboard keyboard;
        private InputSettings previousSettings;
        private PlayerController player;
        private float previousDelta;

        [UnitySetUp]
        public IEnumerator OpenHouse()
        {
            previousDelta = Time.captureDeltaTime;
            Time.captureDeltaTime = 1f / 30f;
            previousSettings = InputSystem.settings;
            var settings = Object.Instantiate(previousSettings);
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings = settings;
            keyboard = InputSystem.AddDevice<Keyboard>();
            yield return SceneManager.LoadSceneAsync("Chapter01_House");
            player = Object.FindFirstObjectByType<PlayerController>();
            Assert.That(player, Is.Not.Null);
            player.Input.SendMessage("OnApplicationFocus", true);
            for (int i = 0; i < 8; i++) yield return null;
        }

        [TearDown]
        public void ResetInput()
        {
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            if (previousSettings != null)
            {
                var settings = InputSystem.settings;
                InputSystem.settings = previousSettings;
                Object.Destroy(settings);
                previousSettings = null;
            }
            Time.captureDeltaTime = previousDelta;
        }

        [UnityTest]
        public IEnumerator CompleteSeed5AndRestart() => CompleteSeed(5, true);

        [UnityTest]
        public IEnumerator LowLightingFallbackChangesShadowFilteringWithoutActivatingTheFlashlight()
        {
            var quality = Object.FindFirstObjectByType<HouseLightingQuality>();
            Assert.That(quality, Is.Not.Null);
            var beam = Camera.main.GetComponent<Light>();
            bool previous = quality.Low;
            const string preference = "bts.house.lowLighting";
            bool hadPreference = PlayerPrefs.HasKey(preference);
            yield return Tap(Key.Escape);
            try
            {
                var ui = player.Input.GetComponent<SandboxInputDemo>().SafeArea;
                var button = ui.Find("Pause options/Lighting quality").GetComponent<UnityEngine.UI.Button>();
                Assert.That(button.isActiveAndEnabled, Is.True);
                button.onClick.Invoke();
                Assert.That(quality.Low, Is.EqualTo(!previous));
                Assert.That(beam.shadows, Is.EqualTo(LightShadows.Hard));
                Assert.That(beam.range, Is.EqualTo(8f), "Quality must preserve the exploration beam.");
                Assert.That(LightmapSettings.lightmaps, Is.Not.Empty);
                Assert.That(beam.enabled, Is.False, "The fallback must not activate a flashlight before pickup.");
            }
            finally
            {
                if (quality.Low != previous) quality.Toggle();
                if (!hadPreference)
                {
                    PlayerPrefs.DeleteKey(preference);
                    PlayerPrefs.Save();
                }
                player.Input.SetPaused(false);
            }
        }

        [UnityTest]
        public IEnumerator CompleteSeed42() => CompleteSeed(42, false);

        [UnityTest]
        public IEnumerator CompleteSeed1337() => CompleteSeed(1337, false);

        private IEnumerator CompleteSeed(int seed, bool verifyRestart)
        {
            void SeedScene(Scene scene, LoadSceneMode mode) =>
                Object.FindFirstObjectByType<HouseObjectives>().Begin(seed);
            SceneManager.sceneLoaded += SeedScene;
            try
            {
                yield return SceneManager.LoadSceneAsync("Chapter01_House");
            }
            finally
            {
                SceneManager.sceneLoaded -= SeedScene;
            }
            player = Object.FindFirstObjectByType<PlayerController>();
            player.Input.SendMessage("OnApplicationFocus", true);
            for (int frame = 0; frame < 5; frame++) yield return null;
            var house = Object.FindFirstObjectByType<HouseObjectives>();
            Assert.That(house.RunSeed, Is.EqualTo(seed));
            var interaction = Camera.main.GetComponent<PlayerInteraction>();
            var ui = player.Input.GetComponent<SandboxInputDemo>().SafeArea;
            var exit = GameObject.Find("Front exit").GetComponent<SlidingDoor>();
            var basement = GameObject.Find("Basement door").GetComponent<SlidingDoor>();

            yield return Tap(Key.F);
            Assert.That(interaction.Flashlight.IsAvailable || interaction.Flashlight.IsOn, Is.False);
            yield return Use("Front exit");
            Assert.That(exit.IsOpen, Is.False);
            yield return Use("Flashlight pickup");
            yield return Tap(Key.F);
            Assert.That(interaction.Flashlight.IsOn, Is.True);
            if (verifyRestart)
            {
                yield return Walk(0, 4);
                yield return Walk(5, 4);
                yield return Walk(6.7f, 4.5f);
                yield return Walk(5, 4);
                yield return Walk(0, 4);
                yield return Walk(-5, 4);
                yield return Walk(-5, 1.3f);
                yield return Walk(-7, 1.3f);
                yield return Walk(-5, 1.3f);
                yield return Walk(-5, 4);
                yield return Walk(0, 4);
            }

            var key = GameObject.Find("Basement key").transform.position;
            var fuse = GameObject.Find("Replacement fuse").transform.position;
            Assert.That(key, Is.Not.EqualTo(fuse));
            yield return CollectAtSite("Basement key", key);
            yield return Walk(0, 10.5f);
            yield return Use("Basement door");
            Assert.That(basement.IsOpen, Is.False, "The key alone cannot bypass the power gate.");
            yield return Use("Fuse box");
            Assert.That(house.PowerRestored, Is.False, "The fuse is required.");
            yield return CollectAtSite("Replacement fuse", fuse);
            yield return Walk(0, 10.5f);
            yield return Use("Fuse box");
            Assert.That(house.PowerRestored, Is.True);
            Assert.That(GameObject.Find("Restored hall light").GetComponent<Light>().enabled, Is.True);
            yield return Use("Basement door");
            Assert.That(basement.IsOpen, Is.True);
            yield return Walk(0, 19.5f);
            Assert.That(player.transform.position.y, Is.EqualTo(-2.16f).Within(.12f));
            yield return Use("Diary");
            var clue = interaction.PanelText;
            Assert.That(clue, Does.Contain("Front door code:"));
            string code = string.Concat(System.Linq.Enumerable.Where(clue, char.IsDigit));
            Assert.That(code, Has.Length.EqualTo(3));
            yield return Tap(Key.E);
            yield return Walk(0, 1);
            Assert.That(player.transform.position.y, Is.EqualTo(0).Within(.12f));

            yield return Use("Exit keypad");
            var keypad = ui.Find("Front keypad");
            Assert.That(keypad.gameObject.activeInHierarchy, Is.True);
            if (verifyRestart)
            {
                yield return Tap(Key.Escape);
                Assert.That(keypad.gameObject.activeInHierarchy, Is.False);
                yield return Tap(Key.Escape);
                Assert.That(keypad.gameObject.activeInHierarchy, Is.True);
            }
            for (int i = 0; i < 3; i++) Click(keypad, "0");
            Assert.That(house.ExitUnlocked, Is.False);
            Assert.That(exit.IsOpen, Is.False);
            if (verifyRestart)
            {
                yield return TouchDigit(keypad, code[0].ToString());
                // Device removal clears captures. Let the keyboard observe its neutral state before moving.
                yield return null;
            }
            else
                Click(keypad, code[0].ToString());
            for (int i = 1; i < code.Length; i++) Click(keypad, code[i].ToString());
            Assert.That(house.ExitUnlocked, Is.True);
            Assert.That(exit.IsOpen, Is.True);
            foreach (string id in new[] { HouseObjectives.FlashlightId, HouseObjectives.KeyId, HouseObjectives.FuseId, HouseObjectives.DiaryId })
                Assert.That(interaction.Inventory.Contains(id), Is.True, id);
            Assert.That(interaction.Inventory.Count, Is.EqualTo(4));

            Aim(new Vector3(0, 0, -1.65f));
            Keys(Key.W);
            for (int frame = 0; frame < 120 && !house.Completed; frame++) yield return null;
            Keys();
            Assert.That(house.Completed, Is.True, $"Player stopped at {player.transform.position}.");
            Assert.That(player.transform.position.z, Is.LessThan(-1));
            Assert.That(ui.Find("House completion").gameObject.activeInHierarchy, Is.True);
            Debug.Log($"House seed {seed} completed in {house.CompletionSeconds:F1} simulation seconds. Key {key}, fuse {fuse}.");
            if (!verifyRestart) yield break;

            Click(ui.Find("House completion"), "Restart from start");
            for (int frame = 0; frame < 120 && house != null; frame++) yield return null;
            Assert.That(house == null, Is.True);
            yield return null;
            var restarted = Object.FindFirstObjectByType<HouseObjectives>();
            var newInteraction = Camera.main.GetComponent<PlayerInteraction>();
            Assert.That(restarted.Completed || restarted.PowerRestored || restarted.ExitUnlocked, Is.False);
            Assert.That(newInteraction.Inventory.Count, Is.Zero);
            Assert.That(newInteraction.Flashlight.IsAvailable, Is.False);
            Assert.That(GameObject.Find("Basement key"), Is.Not.Null);
        }

        private IEnumerator CollectAtSite(string name, Vector3 point)
        {
            Assert.That(point, Is.EqualTo(new Vector3(-6, 1.05f, 3))
                .Or.EqualTo(new Vector3(-6, 1.05f, 10)).Or.EqualTo(new Vector3(5.6f, 1.05f, 10)));
            float hallZ = point.z < 6 ? 4 : 9;
            yield return Walk(0, hallZ);
            yield return Walk(point.x, hallZ);
            yield return Use(name);
            Assert.That(GameObject.Find(name), Is.Null);
            yield return Walk(0, hallZ);
        }

        private static void Click(Transform panel, string name) =>
            panel.Find(name).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();

        private static IEnumerator TouchDigit(Transform keypad, string name)
        {
            var screen = InputSystem.AddDevice<Touchscreen>();
            try
            {
                Canvas.ForceUpdateCanvases();
                var point = Center(keypad, name);
                Touch(screen, 41, UnityEngine.InputSystem.TouchPhase.Began, point);
                yield return null;
                Touch(screen, 41, UnityEngine.InputSystem.TouchPhase.Ended, point);
                yield return null;
                yield return null;
            }
            finally
            {
                InputSystem.RemoveDevice(screen);
            }
        }

        [UnityTest]
        public IEnumerator ClosedDoorsAndWallsBlockPlayerAndNavigationLoopIsBaked()
        {
            yield return Walk(0, 10.55f);
            yield return Use("Basement door");
            Assert.That(GameObject.Find("Basement door").GetComponent<SlidingDoor>().IsOpen, Is.False);
            Aim(new Vector3(0, 0, 20));
            Keys(Key.W);
            for (int i = 0; i < 35; i++) yield return null;
            Assert.That(player.transform.position.z, Is.LessThan(11.65f));
            Keys();
            yield return Walk(0, 6.7f);
            Aim(new Vector3(7, 0, 6.7f));
            Keys(Key.W);
            for (int i = 0; i < 45; i++) yield return null;
            Assert.That(player.transform.position.x, Is.LessThan(1.7f));
            Keys();

            var loop = new[] { new Vector3(0, 0, 4), new Vector3(-5, 0, 4),
                new Vector3(-5, 0, 9), new Vector3(0, 0, 9) };
            for (int i = 0; i < loop.Length; i++)
                AssertPath(loop[i], loop[(i + 1) % loop.Length], 5.5f);
            AssertPath(new Vector3(0, -1.08f, 14.5f), new Vector3(0, -2.16f, 19));
        }

        [UnityTest]
        public IEnumerator TouchJoystickLookAndPauseUseTheSharedHud()
        {
            var screen = InputSystem.AddDevice<Touchscreen>();
            try
            {
                var canvas = player.Input.GetComponent<SandboxInputDemo>().SafeArea;
                Canvas.ForceUpdateCanvases();
                var stick = Center(canvas, "Move");
                var look = Center(canvas, "Look");
                var pause = Center(canvas, "Pause");
                var start = player.transform.position;
                var facing = player.transform.rotation;
                Touch(screen, 10, UnityEngine.InputSystem.TouchPhase.Began, stick + Vector2.up * 35);
                Touch(screen, 11, UnityEngine.InputSystem.TouchPhase.Began, look);
                yield return null;
                Touch(screen, 11, UnityEngine.InputSystem.TouchPhase.Moved, look + Vector2.right * 30);
                for (int i = 0; i < 7; i++) yield return null;
                Assert.That(Vector3.Distance(start, player.transform.position), Is.GreaterThan(.04f));
                Assert.That(Quaternion.Angle(facing, player.transform.rotation), Is.GreaterThan(1f));
                Touch(screen, 12, UnityEngine.InputSystem.TouchPhase.Began, pause);
                Touch(screen, 12, UnityEngine.InputSystem.TouchPhase.Ended, pause);
                yield return null;
                yield return null;
                Assert.That(player.Input.IsPaused, Is.True);
                Assert.That(player.Input.Move, Is.EqualTo(Vector2.zero));
                Assert.That(canvas.Find("Survival status").GetComponent<UnityEngine.UI.Text>().text,
                    Does.Contain("Find the flashlight"));
            }
            finally
            {
                player.Input.SetPaused(false);
                InputSystem.RemoveDevice(screen);
            }
        }

        private static void AssertPath(Vector3 start, Vector3 end, float maxLength = float.PositiveInfinity)
        {
            Assert.That(NavMesh.SamplePosition(start, out var from, .6f, NavMesh.AllAreas), Is.True, $"No mesh at {start}");
            Assert.That(NavMesh.SamplePosition(end, out var to, .6f, NavMesh.AllAreas), Is.True, $"No mesh at {end}");
            var path = new NavMeshPath();
            Assert.That(NavMesh.CalculatePath(from.position, to.position, NavMesh.AllAreas, path));
            Assert.That(path.status, Is.EqualTo(NavMeshPathStatus.PathComplete), $"{start} to {end}");
            var corners = path.corners;
            float length = 0;
            for (int i = 1; i < corners.Length; i++)
                length += Vector3.Distance(corners[i - 1], corners[i]);
            Assert.That(length, Is.LessThan(maxLength), $"Unexpected detour from {start} to {end}");
        }

        private IEnumerator Walk(float x, float z)
        {
            var target = new Vector3(x, 0, z);
            for (int i = 0; i < 400; i++)
            {
                if (Vector2.Distance(new Vector2(x, z),
                        new Vector2(player.transform.position.x, player.transform.position.z)) < .10f)
                {
                    Keys();
                    yield return null;
                    yield break;
                }
                Aim(target);
                Keys(Key.W);
                yield return null;
            }
            Assert.Fail($"Could not walk to {target} from {player.transform.position}.");
        }

        private void Aim(Vector3 target)
        {
            target.y = player.transform.position.y;
            player.transform.rotation = Quaternion.LookRotation(target - player.transform.position);
        }

        private IEnumerator Use(string name)
        {
            var target = GameObject.Find(name).transform.position;
            Aim(target);
            Camera.main.transform.LookAt(target);
            yield return null;
            yield return Tap(Key.E);
            Camera.main.transform.localRotation = Quaternion.identity;
        }

        private IEnumerator Tap(Key key)
        {
            Keys(key);
            yield return null;
            yield return null;
            Keys();
            yield return null;
        }

        private void Keys(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

        private static Vector2 Center(Transform parent, string name)
        {
            var target = (RectTransform)parent.Find(name);
            return RectTransformUtility.WorldToScreenPoint(null, target.TransformPoint(target.rect.center));
        }

        private static void Touch(Touchscreen screen, int id, UnityEngine.InputSystem.TouchPhase phase, Vector2 point) =>
            InputSystem.QueueStateEvent(screen, new TouchState { touchId = id, phase = phase, position = point });
    }
}
