using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
        public IEnumerator LowLightingFallbackPreservesTheBeamWithoutActivatingTheFlashlight()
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
        public IEnumerator AudioUsesRealSurfacesAndRespectsVolumePauseAndAppLifecycle()
        {
            var audio = Object.FindFirstObjectByType<HouseAudio>();
            Assert.That(audio, Is.Not.Null);
            Assert.That(HouseAudio.StepSurface(new Vector3(-10, 0, 6)), Is.EqualTo(HouseCue.WoodStep));
            Assert.That(HouseAudio.StepSurface(new Vector3(-7, 3.5f, 9)), Is.EqualTo(HouseCue.TileStep));
            Assert.That(HouseAudio.StepSurface(new Vector3(0, -2.16f, 19)), Is.EqualTo(HouseCue.ConcreteStep));

            var cuePositions = new Vector3(-5.5f,-.9f,19.4f);
            Assert.That(audio.PlayHorror(HouseCue.Whisper, cuePositions), Is.True);
            var spatial = audio.GetComponentsInChildren<AudioSource>().Single(source => source.clip && source.clip.name == "whisper");
            Assert.That(spatial.transform.position, Is.EqualTo(cuePositions));
            Assert.That(spatial.spatialBlend, Is.EqualTo(1));
            Assert.That(spatial.GetComponent<AudioLowPassFilter>().enabled, Is.True);
            Assert.That(spatial.outputAudioMixerGroup.name, Is.EqualTo("Horror"));
            var mixer = spatial.outputAudioMixerGroup.audioMixer;

            const string preference = "bts.audio.Horror";
            bool hadPreference = PlayerPrefs.HasKey(preference);
            float original = audio.GetVolume(HouseAudioBus.Horror);
            try
            {
                audio.SetVolume(HouseAudioBus.Horror, 0);
                yield return new WaitForSecondsRealtime(.4f);
                Assert.That(mixer.GetFloat("HorrorVolume", out float mute), Is.True);
                Assert.That(mute, Is.LessThanOrEqualTo(-79.9f));
                Assert.That(mixer.GetFloat("AmbientVolume", out _), Is.True);
                yield return Tap(Key.Escape);
                Assert.That(audio.PlayHorror(HouseCue.Whisper, cuePositions), Is.False);
                var ui = player.Input.GetComponent<SandboxInputDemo>().SafeArea;
                Click(ui.Find("Pause options"), "Audio");
                Assert.That(ui.Find("Audio settings/Horror volume").GetComponent<UnityEngine.UI.Slider>().value, Is.Zero);
                Click(ui.Find("Audio settings"), "Back");
                yield return Tap(Key.Escape);
                audio.SendMessage("OnApplicationPause", true);
                Assert.That(audio.PlayHorror(HouseCue.Whisper, cuePositions), Is.False);
                audio.SendMessage("OnApplicationPause", false);
                Assert.That(audio.PlayHorror(HouseCue.Whisper, cuePositions), Is.True);
            }
            finally
            {
                audio.SetVolume(HouseAudioBus.Horror, original);
                if (!hadPreference) PlayerPrefs.DeleteKey(preference);
                audio.SaveVolumes();
                player.Input.SetPaused(false);
            }
        }

        [UnityTest]
        public IEnumerator LocomotionAndDamageDispatchPlayerAudio()
        {
            var audio = Object.FindFirstObjectByType<HouseAudio>();
            var sounds = new HashSet<HouseCue>();
            var gaits = new HashSet<PlayerGait>();
            audio.CuePlayed += cue => sounds.Add(cue);
            player.Footstep += step => gaits.Add(step.Gait);
            yield return Walk(0, 4.45f);
            yield return Walk(0, 9.1f, true);
            yield return Walk(0, 3.5f, true);
            yield return Walk(0, 9.1f, true);
            yield return Walk(0, 3.5f, true);
            var vitals = player.GetComponent<PlayerVitals>();
            Assert.That(vitals.Stamina, Is.LessThan(50f));
            var breathing = audio.transform.Find("Breathing").GetComponent<AudioSource>();
            var pulse = audio.transform.Find("Pulse").GetComponent<AudioSource>();
            foreach (var source in new[] { breathing, pulse })
            {
                Assert.That(source.clip, Is.Not.Null);
                Assert.That(source.loop && source.isPlaying, Is.True);
                Assert.That(source.spatialBlend, Is.Zero);
                Assert.That(source.outputAudioMixerGroup.name, Is.EqualTo("Player"));
            }
            Assert.That(breathing.volume, Is.GreaterThan(.06f));
            Assert.That(pulse.volume, Is.GreaterThan(.04f));

            yield return Tap(Key.LeftCtrl);
            yield return Walk(0, 6.5f);
            Assert.That(gaits, Is.EquivalentTo(new[] { PlayerGait.Walk, PlayerGait.Sprint, PlayerGait.Crouch }));
            Assert.That(sounds, Does.Contain(HouseCue.WoodStep));

            vitals.ApplyDamage(15);
            vitals.ApplyDamage(PlayerVitals.MaxHealth);
            Assert.That(vitals.IsDead, Is.True);
            Assert.That(sounds, Is.SupersetOf(new[] { HouseCue.Damage, HouseCue.Death }));
        }

        [UnityTest]
        public IEnumerator CompleteSeed42() => CompleteSeed(42, false);

        [UnityTest]
        public IEnumerator CompleteSeed1337() => CompleteSeed(1337, false);

        [UnityTest]
        public IEnumerator CompleteSeed4WithFuseInUpperStorage() => CompleteSeed(4, false);

        [UnityTest]
        public IEnumerator CompleteSeed6WithFuseInStudy() => CompleteSeed(6, false);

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
            var heard = new HashSet<HouseCue>();
            var audio = Object.FindFirstObjectByType<HouseAudio>();
            Assert.That(audio, Is.Not.Null);
            audio.CuePlayed += cue => heard.Add(cue);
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
                yield return Walk(-5, 2.18f);
                yield return Walk(-6.65f, 2.18f);
                yield return Walk(-6.65f, 1.3f);
                yield return Walk(-6.65f, 2.18f);
                yield return Walk(-5, 2.18f);
                yield return Walk(-5, 4);
                yield return Walk(0, 4);
            }

            yield return Walk(0, 4.47f);
            yield return Walk(-8.7f, 4.47f);
            yield return Walk(-8.7f, 9.95f);
            yield return Walk(-9.3f, 9.95f);
            if (verifyRestart)
            {
                var ledger = GameObject.Find("Dining ledger").GetComponent<Collider>();
                LookAt(ledger.bounds.center);
                yield return null;
                var screen = InputSystem.AddDevice<Touchscreen>();
                try
                {
                    var point = (Vector2)Camera.main.WorldToScreenPoint(ledger.bounds.center);
                    Touch(screen, 31, UnityEngine.InputSystem.TouchPhase.Began, point);
                    yield return null;
                    Touch(screen, 31, UnityEngine.InputSystem.TouchPhase.Ended, point);
                    yield return null;
                    yield return null;
                    Assert.That(InspectionNumbers(ui), Has.Length.EqualTo(3));
                    Click(ui.Find("House note inspection"), "Close note");
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    var prompt = Center(ui, "Context interaction");
                    Touch(screen, 32, UnityEngine.InputSystem.TouchPhase.Began, prompt);
                    yield return null;
                    Touch(screen, 32, UnityEngine.InputSystem.TouchPhase.Ended, prompt);
                    yield return null;
                    yield return null;
                }
                finally
                {
                    InputSystem.RemoveDevice(screen);
                }
            }
            else
                yield return Use("Dining ledger");
            string combination = InspectionNumbers(ui);
            Assert.That(combination, Has.Length.EqualTo(3));
            Click(ui.Find("House note inspection"), "Close note");
            yield return null;
            yield return Walk(-8.7f, 9.95f);
            yield return Walk(-8.7f, 4.47f);
            yield return Walk(0, 4.47f);

            yield return Walk(0, 9);
            yield return Walk(-5.85f, 9);
            yield return Walk(-5.85f, 9.65f);
            yield return Use("Kitchen maintenance note");
            string breakers = InspectionNumbers(ui);
            Assert.That(breakers, Has.Length.EqualTo(3));
            Click(ui.Find("House note inspection"), "Close note");
            yield return null;
            yield return Walk(-5.85f, 9);
            yield return Walk(0, 9);

            yield return Walk(5.35f, 9);
            yield return Walk(5.35f, 10.45f);
            yield return Use("Ground wash cabinet cupboard");
            for (int i = 0; i < 35; i++) yield return null;
            yield return Use("False panel face");
            Assert.That(GameObject.Find("Loose diary page"), Is.Null, "The false panel requires the study key.");
            yield return Walk(5.35f, 9);
            yield return Walk(0, 9);

            yield return ClimbDiningStair();
            yield return Walk(4.2f, 6.15f);
            yield return Walk(4.2f, 2.65f);
            yield return Use("Drawer front");
            var study = ui.Find("Study lock inspection");
            Assert.That(study.gameObject.activeInHierarchy, Is.True);
            for (int i = 0; i < 3; i++) Click(study, "0");
            Assert.That(house.DrawerUnlocked, Is.False);
            Assert.That(GameObject.Find("Small compartment key"), Is.Null);
            foreach (char digit in combination) Click(study, digit.ToString());
            Assert.That(house.DrawerUnlocked, Is.True);
            for (int i = 0; i < 35; i++) yield return null;
            yield return Use("Folded drawer letter");
            Assert.That(ui.Find("House note inspection").gameObject.activeInHierarchy, Is.True);
            Click(ui.Find("House note inspection"), "Close note");
            yield return Use("Small compartment key");
            Assert.That(interaction.Inventory.Contains(HouseObjectives.CompartmentKeyId), Is.True);
            yield return Walk(4.2f, 6.15f);
            yield return DescendServiceStair();

            if (!verifyRestart) yield return CollectLoosePage(ui);
            string middle = pageDigit;

            var key = GameObject.Find("Basement key").transform.position;
            var fuse = GameObject.Find("Replacement fuse").transform.position;
            AssertSurfaceContact("Basement key");
            AssertSurfaceContact("Replacement fuse");
            Assert.That(key, Is.Not.EqualTo(fuse));
            Assert.That(key.y > 4f, Is.Not.EqualTo(fuse.y > 4f), "Every seed should use both floors.");
            yield return CollectAtSite("Basement key", key);
            yield return Walk(0, 10.5f);
            yield return Use("Basement door");
            Assert.That(basement.IsOpen, Is.False, "The key alone cannot bypass the power gate.");
            yield return Use("Fuse box");
            Assert.That(house.PowerRestored, Is.False, "The fuse is required.");
            var fuseCover = GameObject.Find("Fuse box").GetComponent<HouseFuseCover>();
            Assert.That(fuseCover.Open, Is.True);
            yield return Use("Fuse box");
            Assert.That(house.PowerRestored, Is.False, "Opening the cover must not restore power.");
            yield return CollectAtSite("Replacement fuse", fuse);
            yield return Walk(0, 10.5f);
            yield return Use("Fuse box");
            Assert.That(house.FuseInstalled, Is.True);
            Assert.That(house.PowerRestored, Is.False);
            var breakerPanel = ui.Find("Breaker inspection");
            Assert.That(breakerPanel.gameObject.activeInHierarchy, Is.True);
            // An incorrect second switch must clear the first successful switch.
            Click(breakerPanel, breakers[0].ToString());
            Click(breakerPanel, breakers[2].ToString());
            Assert.That(house.FuseInstalled && interaction.Inventory.Contains(HouseObjectives.FuseId), Is.True);
            Assert.That(house.PowerRestored, Is.False);
            var lens = Object.FindFirstObjectByType<HouseLampLens>().GetComponent<MeshRenderer>();
            var unpoweredLens = lens.sharedMaterial;
            Assert.That(unpoweredLens.shader.name, Is.EqualTo("Universal Render Pipeline/Lit"));
            foreach (char digit in breakers) Click(breakerPanel, digit.ToString());
            yield return null;
            Assert.That(house.PowerRestored, Is.True);
            Assert.That(lens.sharedMaterial, Is.Not.SameAs(unpoweredLens));
            Assert.That(lens.sharedMaterial.shader.name, Is.EqualTo("Universal Render Pipeline/Unlit"));
            Assert.That(GameObject.Find("Restored hall light").GetComponent<Light>().enabled, Is.True);
            yield return Use("Basement door");
            Assert.That(basement.IsOpen, Is.True);
            yield return Walk(0, 19.4f);
            Assert.That(player.transform.position.y, Is.EqualTo(-2.16f).Within(.12f));
            yield return Walk(5.5f, 19.4f);
            yield return Walk(5.5f, 24.35f);
            yield return Walk(0, 24.35f);
            yield return Use("Diary");
            Assert.That(house.DiaryOpen, Is.True);
            var book = ui.Find("Diary inspection");
            Assert.That(book.gameObject.activeInHierarchy, Is.True);
            string clue = System.Array.Find(book.GetComponentsInChildren<UnityEngine.UI.Text>(),
                label => label.text.Contains("front keypad")).text;
            string ends = string.Concat(System.Linq.Enumerable.Where(clue, char.IsDigit));
            if (verifyRestart)
                Assert.That(ends, Has.Length.EqualTo(2), "The main diary must withhold the middle digit until the page is found.");
            else
            {
                Assert.That(ends, Has.Length.EqualTo(3));
                Assert.That(ends[2].ToString(), Is.EqualTo(middle));
            }
            Vector3 diaryPosition = player.transform.position;
            Keys(Key.W);
            for (int i = 0; i < 10; i++) yield return null;
            Assert.That(Vector3.Distance(player.transform.position, diaryPosition), Is.LessThan(.05f));
            Keys();
            yield return null;
            yield return Tap(Key.E);
            Assert.That(house.DiaryOpen, Is.False);
            yield return Walk(-5.5f, 24.35f);
            yield return Walk(-5.5f, 19.4f);
            yield return Walk(0, 19.4f);
            yield return Walk(0, 1);
            Assert.That(player.transform.position.y, Is.EqualTo(0).Within(.12f));

            var keypad = ui.Find("Front keypad");
            if (verifyRestart)
            {
                yield return Use("Exit keypad");
                Assert.That(keypad.gameObject.activeInHierarchy, Is.False);
                yield return CollectLoosePage(ui);
                middle = pageDigit;
                yield return Walk(0, 1);
            }
            string code = $"{ends[0]}{middle}{ends[1]}";
            yield return Use("Exit keypad");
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
            Assert.That(interaction.Inventory.Count, Is.EqualTo(6));

            Aim(new Vector3(0, 0, -1.65f));
            Keys(Key.W);
            for (int frame = 0; frame < 120 && !house.Completed; frame++) yield return null;
            Keys();
            Assert.That(house.Completed, Is.True, $"Player stopped at {player.transform.position}.");
            Assert.That(player.transform.position.z, Is.LessThan(-1));
            Assert.That(ui.Find("House completion").gameObject.activeInHierarchy, Is.True);
            Debug.Log($"House seed {seed} completed in {house.CompletionSeconds:F1} simulation seconds. Key {key}, fuse {fuse}.");
            Assert.That(heard, Is.SupersetOf(new[]
            {
                HouseCue.WoodStep, HouseCue.ConcreteStep, HouseCue.Pickup, HouseCue.FlashlightOn,
                HouseCue.DoorLocked, HouseCue.KeyPickup, HouseCue.KeyUnlock, HouseCue.DrawerOpen,
                HouseCue.FuseCover, HouseCue.FuseInsert, HouseCue.Breaker, HouseCue.PowerRestored,
                HouseCue.Keypad, HouseCue.PuzzleWrong, HouseCue.PuzzleRight, HouseCue.Paper, HouseCue.Exit
            }));
            if (!verifyRestart) yield break;

            Click(ui.Find("House completion"), "Restart from start");
            double deadline = Time.realtimeSinceStartupAsDouble + 15;
            while (house != null && Time.realtimeSinceStartupAsDouble < deadline) yield return null;
            Assert.That(house == null, Is.True, "Restart did not finish loading the house.");
            yield return null;
            var restarted = Object.FindFirstObjectByType<HouseObjectives>();
            var newInteraction = Camera.main.GetComponent<PlayerInteraction>();
            Assert.That(restarted.Completed || restarted.PowerRestored || restarted.ExitUnlocked, Is.False);
            Assert.That(newInteraction.Inventory.Count, Is.Zero);
            Assert.That(newInteraction.Flashlight.IsAvailable, Is.False);
            Assert.That(GameObject.Find("Basement key"), Is.Not.Null);
        }

        private string pageDigit;

        private IEnumerator CollectLoosePage(Transform ui)
        {
            yield return Walk(0, 9);
            yield return Walk(5.35f, 9);
            yield return Walk(5.35f, 10.45f);
            yield return Use("False panel face");
            for (int i = 0; i < 35; i++) yield return null;
            yield return Use("Loose diary page");
            pageDigit = InspectionNumbers(ui);
            Assert.That(pageDigit, Has.Length.EqualTo(1));
            Assert.That(Object.FindFirstObjectByType<HouseObjectives>().HasPage, Is.True);
            Click(ui.Find("House note inspection"), "Close note");
            yield return null;
            yield return Walk(5.35f, 9);
            yield return Walk(0, 9);
        }

        private static string InspectionNumbers(Transform ui)
        {
            var panel = ui.Find("House note inspection");
            Assert.That(panel.gameObject.activeInHierarchy, Is.True);
            var text = panel.GetComponentInChildren<UnityEngine.UI.Text>().text;
            return string.Concat(System.Linq.Enumerable.Where(text, char.IsDigit));
        }

        [UnityTest]
        public IEnumerator InventoryBatteriesAndFirstAidRespectSurvivalLimits()
        {
            yield return Use("Flashlight pickup");
            yield return Tap(Key.F);
            var interaction = Camera.main.GetComponent<PlayerInteraction>();
            var vitals = player.GetComponent<PlayerVitals>();
            var battery = GameObject.Find("Spare battery A").GetComponent<HouseSupply>();
            Vector3 site = battery.transform.position;
            if (site.x < -8)
                yield return CollectAtSite(battery.name, site);
            else
            {
                yield return Walk(0, 9f);
                yield return Walk(-5.7f, 9f);
                yield return Walk(-5.7f, 10.8f);
                yield return Use(battery.name);
                Assert.That(battery.gameObject.activeSelf, Is.False);
                yield return Walk(-5.7f, 9f);
                yield return Walk(0, 9f);
            }
            yield return Walk(0, 9f);
            yield return Walk(5.35f, 9f);
            yield return Walk(5.35f, 10.45f);
            var firstAid = GameObject.Find("First-aid kit bathroom").GetComponent<HouseSupply>();
            yield return Use(firstAid.name);
            Assert.That(interaction.Inventory.Contains(firstAid.Id), Is.True);
            yield return Tap(Key.F);
            yield return Tap(Key.Tab);
            var panel = player.Input.GetComponent<SandboxInputDemo>().SafeArea.Find("Quest panel/Supply actions");
            Assert.That(panel.gameObject.activeInHierarchy, Is.True);
            var heal = panel.Find("First aid action/Use first aid").GetComponent<UnityEngine.UI.Button>();
            Assert.That(heal.interactable, Is.False);
            heal.onClick.Invoke();
            Assert.That(interaction.Inventory.Contains(firstAid.Id), Is.True);
            vitals.ApplyDamage(12f);
            yield return null;
            Assert.That(heal.interactable, Is.True);
            heal.onClick.Invoke();
            Assert.That(vitals.Health, Is.EqualTo(PlayerVitals.MaxHealth));
            Assert.That(interaction.Inventory.Contains(firstAid.Id), Is.False);
            Assert.That(interaction.Flashlight.Charge, Is.LessThan(1f));
            panel.Find("Battery action/Use battery").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.That(interaction.Flashlight.Charge, Is.EqualTo(1f));
            Assert.That(interaction.Inventory.Contains(battery.Id), Is.False);
            yield return Tap(Key.Tab);
            yield return Walk(5.35f, 9f);
            yield return Walk(0, 9f);
            yield return ClimbDiningStair();
            yield return Walk(-6.6f, 6.15f);
            yield return Walk(-6.6f, 9.25f);
            yield return Walk(-5.5f, 10.18f);
            var upperKit = GameObject.Find("First-aid kit upper washstand").GetComponent<HouseSupply>();
            yield return Use(upperKit.name);
            Assert.That(interaction.Inventory.Contains(upperKit.Id), Is.True);
        }

        private IEnumerator CollectAtSite(string name, Vector3 point)
        {
            if (point.y > 4f)
            {
                yield return ClimbDiningStair();
                Vector3 approach = SiteApproach(point);
                yield return Walk(approach.x, 6.15f);
                yield return Walk(approach.x, approach.z);
                yield return Use(name);
                Assert.That(GameObject.Find(name), Is.Null, $"{name} at {point}");
                yield return Walk(approach.x, 6.15f);
                yield return DescendServiceStair();
                yield break;
            }

            if (point.x < -8f)
            {
                yield return Walk(0, 4.47f);
                yield return Walk(-8.7f, 4.47f);
                yield return Walk(-8.7f, 9.95f);
                yield return Walk(-9.3f, 9.95f);
                yield return Use(name);
                Assert.That(GameObject.Find(name), Is.Null, $"{name} at {point}");
                yield return Walk(-8.7f, 9.95f);
                yield return Walk(-8.7f, 4.47f);
                yield return Walk(0, 4.47f);
                yield break;
            }

            float hallZ = point.z < 6 ? 4 : 9;
            yield return Walk(0, hallZ);
            yield return Walk(point.x, hallZ);
            if (point.z < 2f)
                yield return Walk(point.x, 2.65f);
            if (point.x > 4f)
                yield return Walk(point.x, 9.45f);
            yield return Use(name);
            Assert.That(GameObject.Find(name), Is.Null);
            if (point.z < 2f || point.x > 4f)
                yield return Walk(point.x, hallZ);
            yield return Walk(0, hallZ);
        }

        private static void AssertSurfaceContact(string name)
        {
            var pickup = GameObject.Find(name);
            var model = pickup.GetComponentsInChildren<Renderer>();
            float bottom = System.Linq.Enumerable.Min(
                System.Linq.Enumerable.Where(model, renderer => renderer.enabled), renderer => renderer.bounds.min.y);
            var anchors = Object.FindObjectsByType<HouseAnchor>(FindObjectsSortMode.None);
            var site = System.Linq.Enumerable.First(System.Linq.Enumerable.OrderBy(
                System.Linq.Enumerable.Where(anchors, anchor => anchor.StableId.StartsWith("house.key-site.")),
                anchor => Vector3.Distance(pickup.transform.position, anchor.transform.position)));
            Assert.That(bottom - site.transform.position.y, Is.EqualTo(.003f).Within(.006f), site.StableId);
            Assert.That(pickup.GetComponent<Collider>().bounds.min.y,
                Is.GreaterThanOrEqualTo(site.transform.position.y - .008f), name);
        }

        private static Vector3 SiteApproach(Vector3 point)
        {
            if (point.x < -3.5f) return new Vector3(-6, 3.5f, 3.15f);
            if (point.x > 2f) return new Vector3(4.2f, 3.5f, 1.7f);
            if (point.z > 7f) return new Vector3(-.75f, 3.5f, 9.6f);
            return new Vector3(-1.15f, 3.5f, 1.5f);
        }

        private IEnumerator ClimbDiningStair()
        {
            yield return Walk(0, 4.47f);
            yield return Walk(-9.5f, 4.47f);
            yield return Walk(-9.5f, 3.45f);
            yield return Walk(-12.75f, 3.45f);
            yield return Walk(-12.75f, 10.95f);
            Assert.That(player.transform.position.y, Is.EqualTo(3.5f).Within(.12f));
            yield return Walk(-10.25f, 10.95f);
            yield return Walk(-10.25f, 6.15f);
        }

        private IEnumerator DescendServiceStair()
        {
            yield return Walk(8.05f, 6.15f);
            yield return Walk(8.05f, 10.95f);
            yield return Walk(10.15f, 10.95f);
            yield return Walk(10.15f, 3.55f);
            Assert.That(player.transform.position.y, Is.EqualTo(0).Within(.12f));
            yield return Walk(0, 3.93f);
            yield return Walk(0, 4);
        }

        [UnityTest]
        public IEnumerator ExpandedRoomsAndBothEscapeLoopsAreOnTheBakedNavigation()
        {
            yield return null;
            var ground = new Vector3(0, 0, 4);
            var upper = new Vector3(0, 3.5f, 6.1f);
            var lower = new Vector3(0, -2.16f, 19.4f);
            foreach (var door in Object.FindObjectsByType<HingedHouseDoor>(FindObjectsSortMode.None))
                door.RequestOpen(true);
            for (int frame = 0; frame < 35; frame++) yield return null;
            foreach (var point in new[]
            {
                new Vector3(-5,0,4), new Vector3(-5,0,9), new Vector3(5,0,4),
                new Vector3(5,0,9), new Vector3(-9.55f,0,9),
                new Vector3(-12.75f,0,3.45f), new Vector3(10.15f,0,3.55f)
            }) AssertPath(ground, point);
            foreach (var point in new[]
            {
                new Vector3(-6,3.5f,3.2f), new Vector3(-1.15f,3.5f,3.0f),
                new Vector3(4.2f,3.5f,3.1f), new Vector3(-6.6f,3.5f,9.25f),
                new Vector3(-.75f,3.5f,9.25f), new Vector3(-12.75f,3.5f,10.95f),
                new Vector3(10.15f,3.5f,10.95f)
            }) AssertPath(upper, point);
            AssertPath(new Vector3(-12.75f,0,3.45f), new Vector3(-12.75f,3.5f,10.95f), 10f);
            AssertPath(new Vector3(10.15f,0,3.55f), new Vector3(10.15f,3.5f,10.95f), 10f);
            var secret = new Vector3(0, -2.16f, 24.35f);
            foreach (float side in new[] { -5.5f, 5.5f })
            {
                var room = new Vector3(side, -2.16f, 19.4f);
                var rear = new Vector3(side, -2.16f, 24.35f);
                AssertPath(lower, room, 7f);
                AssertPath(room, rear, 6.5f);
                AssertPath(rear, secret, 7f);
            }
            yield return ClimbDiningStair();
            yield return Walk(-6.6f, 6.15f);
            yield return Walk(-6.6f, 9.25f);
            yield return Walk(-6.6f, 6.15f);
            yield return DescendServiceStair();
        }

        [UnityTest]
        public IEnumerator DirectTouchUsesVisiblePickupAndRejectsDragAndHudTouches()
        {
            var pickup = GameObject.Find("Flashlight pickup").GetComponent<Collider>();
            var center = pickup.bounds.center;
            var lamp = Camera.main.GetComponent<PlayerInteraction>().Flashlight;
            var screen = InputSystem.AddDevice<Touchscreen>();
            var ui = player.Input.GetComponent<SandboxInputDemo>().SafeArea;
            try
            {
                Canvas.ForceUpdateCanvases();
                Aim(center);
                Camera.main.transform.LookAt(center);
                Camera.main.transform.Rotate(0, -13, 0);
                yield return null;
                var point = (Vector2)Camera.main.WorldToScreenPoint(center);
                var joystick = Center(ui, "Move");
                Touch(screen, 63, UnityEngine.InputSystem.TouchPhase.Began, joystick);
                yield return null;
                Touch(screen, 63, UnityEngine.InputSystem.TouchPhase.Ended, point);
                yield return null;
                Assert.That(lamp.IsAvailable, Is.False);
                float delta = Screen.safeArea.height / 18f;
                Touch(screen, 64, UnityEngine.InputSystem.TouchPhase.Began, point);
                yield return null;
                Touch(screen, 64, UnityEngine.InputSystem.TouchPhase.Moved, point + Vector2.right * delta);
                yield return null;
                Touch(screen, 64, UnityEngine.InputSystem.TouchPhase.Ended, point);
                yield return null;
                Assert.That(lamp.IsAvailable, Is.False);
                Aim(center);
                Camera.main.transform.LookAt(center);
                Camera.main.transform.Rotate(0, -13, 0);
                yield return null;
                point = Camera.main.WorldToScreenPoint(center);
                var look = Center(ui, "Look");
                Touch(screen, 66, UnityEngine.InputSystem.TouchPhase.Began, look);
                yield return null;
                Touch(screen, 65, UnityEngine.InputSystem.TouchPhase.Began, point);
                yield return null;
                Touch(screen, 65, UnityEngine.InputSystem.TouchPhase.Moved,
                    point + Vector2.right * (9f / 540f * Screen.safeArea.height));
                yield return null;
                Touch(screen, 65, UnityEngine.InputSystem.TouchPhase.Ended, point);
                yield return null;
                Touch(screen, 66, UnityEngine.InputSystem.TouchPhase.Ended, look);
                yield return null;
                Assert.That(lamp.IsAvailable, Is.True);
                Assert.That(Camera.main.GetComponent<PlayerInteraction>().Inventory.Count, Is.EqualTo(1));
            }
            finally
            {
                InputSystem.RemoveDevice(screen);
                Camera.main.transform.localRotation = Quaternion.identity;
            }
        }

        [UnityTest]
        public IEnumerator ContextPromptRevalidatesItsDoorAndUsesTheSameActionAsDirectTapAndInteract()
        {
            yield return Walk(0, 4);
            var door = GameObject.Find("Guest bedroom door").GetComponent<HingedHouseDoor>();
            var collider = door.GetComponent<Collider>();
            int operations = 0;
            door.MotionStarted += _ => operations++;
            var screen = InputSystem.AddDevice<Touchscreen>();
            var ui = player.Input.GetComponent<SandboxInputDemo>().SafeArea;
            try
            {
                LookAt(collider.bounds.center);
                yield return null;
                var prompt = Center(ui, "Context interaction");
                Touch(screen, 71, UnityEngine.InputSystem.TouchPhase.Began, prompt);
                yield return null;
                LookAt(new Vector3(0, 1.55f, 10));
                yield return null;
                Touch(screen, 71, UnityEngine.InputSystem.TouchPhase.Ended, prompt);
                yield return null;
                Assert.That(operations, Is.Zero, "A stale prompt must not operate its old door.");

                LookAt(collider.bounds.center);
                yield return null;
                prompt = Center(ui, "Context interaction");
                Touch(screen, 72, UnityEngine.InputSystem.TouchPhase.Began, prompt);
                yield return null;
                Touch(screen, 72, UnityEngine.InputSystem.TouchPhase.Ended, prompt);
                for (int i = 0; i < 16; i++) yield return null;
                Assert.That(door.IsOpen, Is.True);
                Assert.That(operations, Is.EqualTo(1));

                Camera.main.transform.localRotation = Quaternion.identity;
                yield return Walk(1.05f, 4.15f);
                LookAt(collider.bounds.center);
                Camera.main.transform.Rotate(0, -13, 0);
                yield return null;
                var point = (Vector2)Camera.main.WorldToScreenPoint(collider.bounds.center);
                Touch(screen, 73, UnityEngine.InputSystem.TouchPhase.Began, point);
                yield return null;
                Touch(screen, 73, UnityEngine.InputSystem.TouchPhase.Ended, point);
                for (int i = 0; i < 16; i++) yield return null;
                Assert.That(door.IsOpen, Is.False);
                Assert.That(operations, Is.EqualTo(2));

                yield return Use("Guest bedroom door");
                Assert.That(operations, Is.EqualTo(3));
            }
            finally
            {
                InputSystem.RemoveDevice(screen);
                Camera.main.transform.localRotation = Quaternion.identity;
            }
        }

        [UnityTest]
        public IEnumerator RoomDoorOpensClosesAndAllowsTravelInBothDirections()
        {
            yield return Walk(0, 4, sprint: true);
            var door = GameObject.Find("Guest bedroom door").GetComponent<HingedHouseDoor>();
            Assert.That(door.IsOpen, Is.False);
            yield return Walk(5, 4, sprint: true);
            Assert.That(door.IsOpen, Is.True);
            door.RequestOpen(false);
            for (int i = 0; i < 16; i++) yield return null;
            Assert.That(door.IsOpen, Is.False);
            yield return Walk(0, 4, sprint: true);
            Assert.That(door.IsOpen, Is.True);
            yield return Walk(-9.45f, 4, sprint: true);
            yield return Walk(-9.45f, 4.7f);
            yield return Walk(-8.65f, 4.7f);
            yield return Walk(-8.65f, 9);
            yield return Walk(0, 9, sprint: true);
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

        private IEnumerator Walk(float x, float z, bool sprint = false)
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
                if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward,
                    out var hit, 1.4f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                    && hit.collider.GetComponentInParent<HingedHouseDoor>() is { Opening: false })
                {
                    yield return Tap(Key.E);
                    for (int wait = 0; wait < 13; wait++) yield return null;
                }
                if (sprint) Keys(Key.W, Key.LeftShift);
                else Keys(Key.W);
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
            var fixture = GameObject.Find(name);
            var box = fixture.GetComponent<Collider>();
            var childCollider = box == null ? fixture.GetComponentInChildren<Collider>() : box;
            LookAt(childCollider != null ? childCollider.bounds.center : fixture.transform.position);
            yield return null;
            if (fixture.GetComponent<QuestPickup>() != null || fixture.GetComponent<HouseNote>() != null || fixture.GetComponent<HouseSupply>() != null || name == "Diary")
            {
                var camera = Camera.main.transform;
                var hits = Physics.RaycastAll(camera.position, camera.forward, 2.5f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                var hit = System.Linq.Enumerable.FirstOrDefault(System.Linq.Enumerable.OrderBy(
                    System.Linq.Enumerable.Where(hits, candidate => !candidate.collider.transform.IsChildOf(player.transform)),
                    candidate => candidate.distance));
                Assert.That(hit.collider != null && hit.collider.GetComponentInParent<InteractionTarget>() == fixture.GetComponent<InteractionTarget>(),
                    Is.True, $"{name} from {camera.position} toward {box.bounds.center}. First environmental hit: {hit.collider?.name}");
            }
            yield return Tap(Key.E);
            Camera.main.transform.localRotation = Quaternion.identity;
        }

        private void LookAt(Vector3 target)
        {
            Aim(target);
            Camera.main.transform.LookAt(target);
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
