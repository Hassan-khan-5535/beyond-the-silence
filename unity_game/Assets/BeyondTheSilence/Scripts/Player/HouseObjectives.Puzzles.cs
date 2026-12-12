using System;
using UnityEngine;
using UnityEngine.UI;
using BeyondTheSilence.Input;

namespace BeyondTheSilence.Player
{
    public sealed partial class HouseObjectives
    {
        public const string PageId = "house.diary-page";
        public const string CompartmentKeyId = "house.compartment-key";
        private static readonly string[] StudyCodes = { "263", "582", "731", "946", "318" };
        private const string BreakerOrder = "213";

        [SerializeField] private HouseSupply[] supplies;
        private GameObject readingPanel;
        private GameObject combinationPanel;
        private GameObject breakerPanel;
        private GameObject inspection;
        private Text readingText;
        private Text combinationText;
        private Text breakerText;
        private Text diaryPage;
        private HouseDrawer currentDrawer;
        private int inspectionFrame;
        private string combinationAttempt = "";
        private int breakerProgress;
        private string StudyCode => StudyCodes[(int)((uint)RunSeed % StudyCodes.Length)];

        public bool DrawerUnlocked { get; private set; }
        public bool FuseInstalled { get; private set; }
        public bool HasPage => interaction != null && interaction.Inventory.Contains(PageId);
        public event Action DrawerUnlockedEvent;
        public event Action<int, bool> BreakerOperated;
        public event Action<HouseSupply.Kind> SupplyUsed;

        internal string StudyClue => $"Household ledger\n\nStudy drawer: {StudyCode}.\nHe changes the lock every time I open his desk.";
        internal string BreakerClue => $"Hall fuse box service note\n\nFit the spare fuse, then switch {BreakerOrder[0]}, {BreakerOrder[1]}, {BreakerOrder[2]} in that order.\nIf a switch trips, start over. Leave the fuse in.";
        internal string PageClue => $"Loose diary page\n\nThe middle digit of the front keypad is {ExitCode[1]}. The first and last are still in my diary below.";

        internal void Read(string text)
        {
            readingText.text = text;
            ShowInspection(readingPanel);
        }

        internal void OpenCombination(HouseDrawer drawer)
        {
            currentDrawer = drawer;
            ClearCombination();
            ShowInspection(combinationPanel);
        }

        internal void InstallFuse()
        {
            FuseInstalled = true;
            OpenBreakers();
        }

        internal void OpenBreakers()
        {
            breakerText.text = breakerProgress == 0 ? "Hall breakers\nChoose the first switch"
                : $"Hall breakers\n{breakerProgress} of 3 engaged";
            ShowInspection(breakerPanel);
        }

        private void ClearCombination()
        {
            combinationAttempt = "";
            combinationText.text = "Study drawer\nEnter three digits";
        }

        private bool AcceptsInput(GameObject panel) =>
            inspection == panel && panel.activeInHierarchy && player.isActiveAndEnabled && !player.Input.IsPaused;

        private void EnterCombination(string digit)
        {
            if (!AcceptsInput(combinationPanel) || DrawerUnlocked) return;
            HouseAudio.World(this, HouseCue.Keypad, currentDrawer.transform.position);
            combinationAttempt += digit;
            combinationText.text = combinationAttempt;
            if (combinationAttempt.Length < StudyCode.Length) return;
            if (combinationAttempt != StudyCode)
            {
                combinationAttempt = "";
                HouseAudio.World(this, HouseCue.PuzzleWrong, currentDrawer.transform.position);
                combinationText.text = "Wrong combination. Try again.";
                return;
            }
            DrawerUnlocked = true;
            HouseAudio.World(this, HouseCue.PuzzleRight, currentDrawer.transform.position);
            currentDrawer.SetOpen(true);
            DrawerUnlockedEvent?.Invoke();
            CloseInspection();
        }

        private void OperateBreaker(int number)
        {
            if (!AcceptsInput(breakerPanel) || !FuseInstalled || PowerRestored) return;
            bool correct = BreakerOrder[breakerProgress] == '0' + number;
            breakerProgress = correct ? breakerProgress + 1 : 0;
            Vector3 fuseBox = new Vector3(1.62f, 1.43f, 10.4f);
            HouseAudio.World(this, HouseCue.Breaker, fuseBox);
            if (!correct) HouseAudio.World(this, HouseCue.PuzzleWrong, fuseBox);
            if (breakerProgress == BreakerOrder.Length)
            {
                RestorePower();
                CloseInspection();
            }
            else
                breakerText.text = correct ? $"{breakerProgress} of 3 engaged" : "Sequence tripped. Start again.";
            BreakerOperated?.Invoke(number, correct);
        }

        private void ShowInspection(GameObject panel)
        {
            inspection = panel;
            inspectionFrame = Time.frameCount;
            interaction.WorldInteractionBlocked = true;
            player.Input.SetInspection(true);
            panel.SetActive(true);
        }

        private void CloseInspection()
        {
            inspection.SetActive(false);
            inspection = null;
            currentDrawer = null;
            player.Input.SetInspection(false);
            interaction.WorldInteractionBlocked = false;
        }

        private void UpdatePuzzlePanel()
        {
            if (inspection == null) return;
            if (!player.isActiveAndEnabled ||
                (Time.frameCount != inspectionFrame && !player.Input.IsPaused && (player.Input.Pressed & InputPress.Interact) != 0))
                CloseInspection();
            else
                inspection.SetActive(!player.Input.IsPaused);
        }

        private void CreatePuzzlePanels(SandboxInputDemo demo)
        {
            readingPanel = Panel(demo, "House note inspection");
            readingPanel.GetComponent<RectTransform>().anchorMin = new Vector2(.24f, .19f);
            readingPanel.GetComponent<RectTransform>().anchorMax = new Vector2(.76f, .84f);
            readingPanel.GetComponent<Image>().color = new Color(.77f, .67f, .49f);
            readingText = demo.Label("", readingPanel.transform, new Vector2(.06f, .25f), new Vector2(.94f, .95f));
            readingText.color = new Color(.16f, .085f, .04f);
            readingText.fontStyle = FontStyle.Italic;
            Button(demo, readingPanel.transform, "Close note", .30f, .045f, .70f, .20f, CloseInspection);
            readingPanel.SetActive(false);

            combinationPanel = Panel(demo, "Study lock inspection");
            combinationText = demo.Label("", combinationPanel.transform, new Vector2(0, .77f), Vector2.one);
            for (int i = 0; i < 9; i++)
            {
                string digit = (i + 1).ToString();
                float left = .06f + i % 3 * .30f;
                float bottom = .57f - i / 3 * .18f;
                Button(demo, combinationPanel.transform, digit, left, bottom, left + .27f, bottom + .15f, () => EnterCombination(digit));
            }
            Button(demo, combinationPanel.transform, "Clear", .06f, .04f, .33f, .19f, ClearCombination);
            Button(demo, combinationPanel.transform, "0", .36f, .04f, .63f, .19f, () => EnterCombination("0"));
            Button(demo, combinationPanel.transform, "Close", .66f, .04f, .93f, .19f, CloseInspection);
            combinationPanel.SetActive(false);

            breakerPanel = Panel(demo, "Breaker inspection");
            breakerText = demo.Label("", breakerPanel.transform, new Vector2(.04f, .64f), new Vector2(.96f, .96f));
            for (int index = 0; index < 3; index++)
            {
                int number = index + 1;
                float left = .06f + index * .30f;
                Button(demo, breakerPanel.transform, number.ToString(), left, .31f, left + .27f, .60f, () => OperateBreaker(number));
            }
            Button(demo, breakerPanel.transform, "Close", .30f, .06f, .70f, .24f, CloseInspection);
            breakerPanel.SetActive(false);
        }

        private void PlaceSupplies(int runSeed)
        {
            var random = new System.Random(runSeed ^ 0x531d);
            int batteries = Difficulty.spareBatteries;
            int kits = Difficulty.firstAidKits;
            foreach (var supply in supplies)
            {
                supply.Place(random);
                if ((supply.Type == HouseSupply.Kind.Battery ? batteries-- : kits--) <= 0)
                    supply.gameObject.SetActive(false);
            }
        }

        private HouseSupply FindSupply(HouseSupply.Kind kind)
        {
            foreach (var supply in supplies)
                if (supply.Type == kind && interaction.Inventory.Contains(supply.Id)) return supply;
            return null;
        }

        public bool CanUseSupply(HouseSupply.Kind kind)
        {
            if (!interaction.InventoryOpen || !interaction.Available || player.Input.IsPaused || FindSupply(kind) == null)
                return false;
            return kind == HouseSupply.Kind.Battery
                ? interaction.Flashlight.IsAvailable && interaction.Flashlight.Charge < 1f
                : player.GetComponent<PlayerVitals>().Health < PlayerVitals.MaxHealth;
        }

        public void UseSupply(HouseSupply.Kind kind)
        {
            if (!CanUseSupply(kind)) return;
            var supply = FindSupply(kind);
            bool used = kind == HouseSupply.Kind.Battery ? interaction.Flashlight.ReplaceBattery()
                : player.GetComponent<PlayerVitals>().TryHeal(supply.HealAmount);
            if (!used) return;
            interaction.Inventory.Consume(supply.Id);
            interaction.RefreshInventory();
            SupplyUsed?.Invoke(kind);
            HouseAudio.Local(this, kind == HouseSupply.Kind.Battery ? HouseCue.Battery : HouseCue.FirstAid);
        }
    }
}
