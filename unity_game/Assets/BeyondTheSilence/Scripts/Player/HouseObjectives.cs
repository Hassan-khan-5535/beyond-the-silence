using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using BeyondTheSilence.Input;

namespace BeyondTheSilence.Player
{
    [RequireComponent(typeof(SandboxInputDemo))]
    [DefaultExecutionOrder(115)]
    public sealed partial class HouseObjectives : MonoBehaviour
    {
        public const string KeyId = "house.basement-key";
        public const string FuseId = "house.fuse";
        public const string DiaryId = "house.diary";
        public const string FlashlightId = "house.flashlight";
        private const string ExitCode = "417";


        [SerializeField] private int seed = -1;
        [SerializeField] private HouseAnchor[] itemSites;
        [SerializeField] private HouseAnchor[] upperItemSites;
        [SerializeField] private QuestPickup basementKey;
        [SerializeField] private QuestPickup fuse;
        [SerializeField] private SlidingDoor basementDoor;
        [SerializeField] private SlidingDoor exitDoor;
        [SerializeField] private Transform escapeThreshold;
        [SerializeField] private Light poweredLight;
        [SerializeField] private DifficultyConfig difficultyConfig;

        private PlayerController player;
        private PlayerInteraction interaction;
        private GameObject keypad;
        private Text keypadText;
        private GameObject completion;
        private GameObject diary;
        private Text completionText;
        private Transform keypadTarget;
        private string digits = "";
        private float startedAt;
        private bool initialized;
        private bool restarting;
        private bool keyUpstairs;
        public int RunSeed { get; private set; }
        public DifficultyProfile Difficulty { get; private set; } = DifficultyConfig.MediumBaseline;
        internal Light PoweredLight => poweredLight;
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
                if (!interaction.Inventory.Contains(FuseId))
                    return keyUpstairs ? "Find the fuse downstairs" : "Find the fuse upstairs";
                if (!FuseInstalled) return "Fit the fuse in the hall box";
                if (!PowerRestored) return Difficulty.puzzleHints
                    ? "Set the hall breakers. Check the kitchen note" : "Set the hall breakers";
                if (!interaction.Inventory.Contains(KeyId))
                    return keyUpstairs ? "Find the basement key upstairs" : "Find the basement key downstairs";
                if (!basementDoor.IsOpen) return "Unlock the basement door";
                if (!interaction.Inventory.Contains(DiaryId)) return "Find the diary in the basement";
                if (!DrawerUnlocked) return Difficulty.puzzleHints
                    ? "Find the study drawer combination in the dining room" : "Unlock the study drawer";
                if (!HasPage) return Difficulty.puzzleHints
                    ? "Follow the study drawer letter to the missing page" : "Find the missing page";
                if (!ExitUnlocked) return "Combine the diary and loose page at the front keypad";
                return "Leave through the front door";
            }
        }

        private void Start()
        {
            if (!initialized)
                Begin(seed >= 0 ? seed : Guid.NewGuid().GetHashCode() & int.MaxValue,
                    HorrorDifficultyDeveloperMenu.NextDifficulty);
            var demo = GetComponent<SandboxInputDemo>();
            player.Input.WorldTapsEnabled = true;
            CreateDiary(demo);
            CreatePuzzlePanels(demo);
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
        public void Begin(int runSeed, HouseDifficulty difficulty = HouseDifficulty.Medium)
        {
            if (initialized) return;
            initialized = true;
            RunSeed = runSeed;
            Difficulty = difficultyConfig != null ? difficultyConfig.Get(difficulty) : DifficultyConfig.MediumBaseline;
            startedAt = Time.time;
            var random = new System.Random(runSeed);
            var groundSite = itemSites[random.Next(itemSites.Length)];
            var upperSite = upperItemSites[random.Next(upperItemSites.Length)];
            keyUpstairs = random.Next(2) == 0;
            basementKey.SeatOn((keyUpstairs ? upperSite : groundSite).transform.position);
            fuse.SeatOn((keyUpstairs ? groundSite : upperSite).transform.position);
            interaction = Camera.main.GetComponent<PlayerInteraction>();
            player = interaction.GetComponentInParent<PlayerController>();
            interaction.Flashlight.SetAvailable(false);
            interaction.Flashlight.BatteryConsumption = Mathf.Max(.1f, Difficulty.batteryConsumption);
            PlaceSupplies(runSeed);
        }

        private void RestorePower()
        {
            PowerRestored = true;
            poweredLight.enabled = true;
            HouseAudio.World(this, HouseCue.PowerRestored, poweredLight.transform.position);
        }

        public bool DiaryOpen { get; private set; }

        internal void OpenDiary()
        {
            if (DiaryOpen || !interaction.Inventory.Contains(DiaryId)) return;
            DiaryOpen = true;
            interaction.WorldInteractionBlocked = true;
            player.Input.SetInspection(true);
            diaryPage.text = $"The front keypad needs three digits.\n\nFirst: {ExitCode[0]}\nMiddle: written on the loose page\nLast: {ExitCode[2]}"
                + (HasPage ? $"\n\nLoose page: middle digit {ExitCode[1]}" : "\n\nThe loose page is missing.");
            diary.SetActive(true);
        }

        private void CloseDiary()
        {
            DiaryOpen = false;
            diary.SetActive(false);
            player.Input.SetInspection(false);
            interaction.WorldInteractionBlocked = false;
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
            if (!HasPage || !keypad.activeInHierarchy || player.Input.IsPaused || !IsNearKeypad())
                return;
            HouseAudio.World(this, HouseCue.Keypad, keypadTarget.position);
            digits += digit;
            keypadText.text = digits;
            if (digits.Length < ExitCode.Length) return;
            if (digits == ExitCode)
            {
                ExitUnlocked = true;
                HouseAudio.World(this, HouseCue.PuzzleRight, keypadTarget.position);
                CloseKeypad();
                exitDoor.Use(interaction);
            }
            else
            {
                HouseAudio.World(this, HouseCue.PuzzleWrong, keypadTarget.position);
                SetDigits("", "Incorrect code. Try again.");
            }
        }

        private bool IsNearKeypad() =>
            keypadTarget != null && (interaction.transform.position - keypadTarget.position).sqrMagnitude <= 6.25f;

        private void LateUpdate()
        {
            UpdatePuzzlePanel();
            if (DiaryOpen)
            {
                if (!player.isActiveAndEnabled ||
                    (!player.Input.IsPaused && (player.Input.Pressed & InputPress.Interact) != 0))
                    CloseDiary();
                else
                    diary.SetActive(!player.Input.IsPaused);
            }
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
#if DEVELOPMENT_BUILD
            Debug.Log($"[BTS] House escape completed. Seed {RunSeed}, elapsed {CompletionSeconds:F1} s.");
#endif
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

        private void CreateDiary(SandboxInputDemo demo)
        {
            var overlay = SandboxInputDemo.CreateRect("Diary inspection", demo.SafeArea, Vector2.zero, Vector2.one);
            overlay.gameObject.AddComponent<Image>().color = new Color(.04f, .025f, .016f, .88f);
            diary = overlay.gameObject;
            var cover = SandboxInputDemo.CreateRect("Leather cover", overlay, new Vector2(.16f, .19f), new Vector2(.84f, .89f));
            cover.gameObject.AddComponent<Image>().color = new Color(.22f, .103f, .054f);
            Page(.02f, .495f, new Color(.81f, .72f, .54f),
                "7 November\n\nThe bulb in the hall went out again.\nI left the spare fuse where it can be found.");
            diaryPage = Page(.505f, .98f, new Color(.87f, .79f, .62f), "");
            Button(demo, overlay, "Close diary", .41f, .045f, .59f, .155f, CloseDiary);
            diary.SetActive(false);

            Text Page(float left, float right, Color paper, string message)
            {
                var page = SandboxInputDemo.CreateRect("Paper page", cover, new Vector2(left, .045f), new Vector2(right, .96f));
                page.gameObject.AddComponent<Image>().color = paper;
                for (int i = 1; i <= 11; i++)
                {
                    float row = i / 13f;
                    var rule = SandboxInputDemo.CreateRect("Paper ruling", page, new Vector2(.08f, row), new Vector2(.92f, row + .003f));
                    rule.gameObject.AddComponent<Image>().color = new Color(.25f, .17f, .10f, .14f);
                }
                var text = demo.Label(message, page, new Vector2(.10f, .10f), new Vector2(.90f, .90f));
                text.color = new Color(.19f, .095f, .047f);
                text.fontStyle = FontStyle.Italic;
                text.alignment = TextAnchor.MiddleLeft;
                text.resizeTextMaxSize = 27;
                return text;
            }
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
