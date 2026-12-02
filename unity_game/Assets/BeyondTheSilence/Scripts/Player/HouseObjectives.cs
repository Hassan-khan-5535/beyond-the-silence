using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using BeyondTheSilence.Input;

namespace BeyondTheSilence.Player
{
    [RequireComponent(typeof(SandboxInputDemo))]
    [DefaultExecutionOrder(115)]
    public sealed class HouseObjectives : MonoBehaviour
    {
        public const string KeyId = "house.basement-key";
        public const string FuseId = "house.fuse";
        public const string DiaryId = "house.diary";
        public const string FlashlightId = "house.flashlight";
        private const string ExitCode = "417";
        public static string DiaryClue => $"Front door code: {ExitCode[0]} - {ExitCode[1]} - {ExitCode[2]}";

        [SerializeField] private int seed = -1;
        [SerializeField] private HouseAnchor[] itemSites;
        [SerializeField] private QuestPickup basementKey;
        [SerializeField] private QuestPickup fuse;
        [SerializeField] private SlidingDoor basementDoor;
        [SerializeField] private SlidingDoor exitDoor;
        [SerializeField] private Transform escapeThreshold;
        [SerializeField] private Light poweredLight;

        private PlayerController player;
        private PlayerInteraction interaction;
        private GameObject keypad;
        private Text keypadText;
        private GameObject completion;
        private Text completionText;
        private Transform keypadTarget;
        private string digits = "";
        private float startedAt;
        private bool initialized;
        private bool restarting;
        public int RunSeed { get; private set; }
        public bool PowerRestored { get; private set; }
        public bool ExitUnlocked { get; private set; }
        public bool Completed { get; private set; }
        public float CompletionSeconds { get; private set; }
        public string Objective
        {
            get
            {
                if (Completed) return "Escaped the house";
                if (!interaction.Flashlight.IsAvailable) return "Find the flashlight by the entrance";
                if (!interaction.Inventory.Contains(FuseId)) return "Find the fuse upstairs";
                if (!PowerRestored) return "Restore power at the hall fuse box";
                if (!interaction.Inventory.Contains(KeyId)) return "Find the basement key upstairs";
                if (!basementDoor.IsOpen) return "Unlock the basement door";
                if (!interaction.Inventory.Contains(DiaryId)) return "Find the diary in the basement";
                if (!ExitUnlocked) return "Enter the diary code at the front keypad";
                return "Leave through the front door";
            }
        }

        private void Start()
        {
            if (!initialized)
                Begin(seed >= 0 ? seed : Guid.NewGuid().GetHashCode() & int.MaxValue);
            var demo = GetComponent<SandboxInputDemo>();
            keypad = Panel(demo, "Front keypad");
            keypadText = demo.Label("Enter code", keypad.transform, new Vector2(0, .77f), Vector2.one);
            for (int i = 0; i < 9; i++)
            {
                var digit = (i + 1).ToString();
                float left = .06f + i % 3 * .30f;
                float bottom = .57f - i / 3 * .18f;
                Button(demo, keypad.transform, digit, left, bottom, left + .27f, bottom + .15f, () => EnterDigit(digit));
            }
            Button(demo, keypad.transform, "Clear", .06f, .04f, .33f, .19f, () => SetDigits("", "Enter code"));
            Button(demo, keypad.transform, "0", .36f, .04f, .63f, .19f, () => EnterDigit("0"));
            Button(demo, keypad.transform, "Close", .66f, .04f, .93f, .19f, CloseKeypad);
            keypad.SetActive(false);

            completion = Panel(demo, "House completion");
            completionText = demo.Label("", completion.transform, new Vector2(0, .40f), Vector2.one);
            Button(demo, completion.transform, "Restart from start", .15f, .12f, .85f, .35f, Restart);
            completion.SetActive(false);
        }

        // Can be set by the developer or a test before the first frame of the run.
        public void Begin(int runSeed)
        {
            if (initialized) return;
            initialized = true;
            RunSeed = runSeed;
            startedAt = Time.time;
            var random = new System.Random(runSeed);
            int keySite = random.Next(itemSites.Length);
            int fuseSite = (keySite + 1 + random.Next(itemSites.Length - 1)) % itemSites.Length;
            Vector3 height = Vector3.up * 1.05f;
            basementKey.transform.position = itemSites[keySite].transform.position + height;
            fuse.transform.position = itemSites[fuseSite].transform.position + height;
            interaction = Camera.main.GetComponent<PlayerInteraction>();
            player = interaction.GetComponentInParent<PlayerController>();
            interaction.Flashlight.SetAvailable(false);
        }

        internal void RestorePower()
        {
            PowerRestored = true;
            poweredLight.enabled = true;
        }

        internal void OpenKeypad(Transform target)
        {
            keypadTarget = target;
            interaction.WorldInteractionBlocked = true;
            keypad.SetActive(true);
            SetDigits("", "Enter code");
        }

        private void CloseKeypad()
        {
            keypadTarget = null;
            keypad.SetActive(false);
            interaction.WorldInteractionBlocked = false;
        }

        private void SetDigits(string value, string message)
        {
            digits = value;
            keypadText.text = message;
        }

        private void EnterDigit(string digit)
        {
            if (!keypad.activeInHierarchy || player.Input.IsPaused || !IsNearKeypad())
                return;
            digits += digit;
            keypadText.text = digits;
            if (digits.Length < ExitCode.Length) return;
            if (digits == ExitCode)
            {
                ExitUnlocked = true;
                CloseKeypad();
                exitDoor.Use(interaction);
            }
            else
                SetDigits("", "Incorrect code. Try again.");
        }

        private bool IsNearKeypad() =>
            keypadTarget != null && (interaction.transform.position - keypadTarget.position).sqrMagnitude <= 6.25f;

        private void LateUpdate()
        {
            if (keypadTarget != null)
            {
                if (!IsNearKeypad() || !player.isActiveAndEnabled)
                    CloseKeypad();
                else
                    keypad.SetActive(!player.Input.IsPaused);
            }

            if (Completed || player.Input.IsPaused || !player.isActiveAndEnabled || !exitDoor.IsOpen
                || (player.transform.position - escapeThreshold.position).sqrMagnitude > .36f)
                return;
            Completed = true;
            CompletionSeconds = Time.time - startedAt;
            player.enabled = false;
            interaction.WorldInteractionBlocked = true;
            completionText.text = $"You escaped\nTime {TimeSpan.FromSeconds(CompletionSeconds):mm\\:ss}";
            completion.SetActive(true);
        }

        private void Restart()
        {
            if (!Completed || restarting) return;
            restarting = true;
            SceneManager.LoadSceneAsync(gameObject.scene.buildIndex);
        }

        private static GameObject Panel(SandboxInputDemo demo, string name)
        {
            var rect = SandboxInputDemo.CreateRect(name, demo.SafeArea, new Vector2(.32f, .24f), new Vector2(.68f, .80f));
            rect.gameObject.AddComponent<Image>().color = new Color(.06f, .08f, .10f, .98f);
            return rect.gameObject;
        }

        private static void Button(SandboxInputDemo demo, Transform panel, string title,
            float left, float bottom, float right, float top, Action action)
        {
            var rect = SandboxInputDemo.CreateRect(title, panel, new Vector2(left, bottom), new Vector2(right, top));
            var image = rect.gameObject.AddComponent<Image>();
            image.color = new Color(.17f, .23f, .28f);
            demo.Label(title, rect, Vector2.zero, Vector2.one);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => action());
        }
    }
}
