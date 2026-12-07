using BeyondTheSilence.Input;
using UnityEngine;
using UnityEngine.UI;

namespace BeyondTheSilence.Player
{
    [RequireComponent(typeof(SandboxInputDemo))]
    [DefaultExecutionOrder(120)]
    public sealed class SandboxInteractionHud : MonoBehaviour
    {
        private PlayerInteraction interaction;
        [SerializeField] private SlidingDoor objectiveDoor;
        [SerializeField] private string objectivePending = "Open the service shutter";
        [SerializeField] private string objectiveOpened = "Service shutter open";
        [SerializeField] private HouseObjectives house;
        private PlayerVitals vitals;
        private FirstPersonCamera rig;
        private MobileInputController input;
        private Text status;
        private Text motionLabel;
        private Text lightingLabel;
        private HouseLightingQuality lightingQuality;
        private Button menuButton;
        private GameObject pauseOptions;
        private Vector3Int lastPercent = new(-1, -1, -1);
        private bool lastDoorOpen;
        private bool lastBeamOn;
        private string lastObjective;
        public event System.Action ReturnToMenuRequested;

        private HouseAudioSettingsPanel audioSettings;

        private Text crosshair;
        private Text hint;
        private Text panel;
        private GameObject backdrop;
        private GameObject supplyActions;
        private Button batteryButton;
        private Button firstAidButton;

        private void Start()
        {
            var demo = GetComponent<SandboxInputDemo>();
            interaction = Camera.main.GetComponent<PlayerInteraction>();
            var safe = demo.SafeArea;
            vitals = interaction.GetComponentInParent<PlayerVitals>();
            rig = interaction.GetComponent<FirstPersonCamera>();
            input = GetComponent<MobileInputController>();
            lightingQuality = GetComponent<HouseLightingQuality>();
            status = demo.Label("", safe, new Vector2(.39f, .83f), new Vector2(.84f, .99f));
            status.name = "Survival status";
            var options = SandboxInputDemo.CreateRect("Pause options", safe, new Vector2(.28f, .34f), new Vector2(.72f, .69f));
            pauseOptions = options.gameObject;
            var audio = HouseAudio.For(this);
            if (audio)
            {
                options.anchorMin = new Vector2(.28f,.23f);
                options.anchorMax = new Vector2(.72f,.77f);
                audioSettings = new HouseAudioSettingsPanel(demo, audio);
                PauseButton(demo, options, "Audio", .26f, .48f).onClick.AddListener(audioSettings.Open);
            }
            var motionButton = PauseButton(demo, options, "Reduced motion", audio ? .78f : lightingQuality ? .70f : .55f, 1f);
            motionLabel = motionButton.GetComponentInChildren<Text>();
            motionButton.onClick.AddListener(() => rig.SetReducedMotion(!rig.ReducedMotion));
            if (lightingQuality != null)
            {
                var lightingButton = PauseButton(demo, options, "Lighting quality", audio ? .52f : .35f, audio ? .74f : .65f);
                lightingLabel = lightingButton.GetComponentInChildren<Text>();
                lightingButton.onClick.AddListener(lightingQuality.Toggle);
            }
            menuButton = PauseButton(demo, options, "Return to menu", 0f, audio ? .22f : lightingQuality ? .30f : .45f);
            menuButton.onClick.AddListener(() =>
            {
                if (!input.IsPaused || ReturnToMenuRequested == null) return;
                audio?.BeginReturnToMenu();
                ReturnToMenuRequested.Invoke();
            });
            pauseOptions.SetActive(false);
            // Aim uses the full camera viewport, even with asymmetric safe-area insets.
            crosshair = demo.Label("+", safe.parent, new Vector2(.48f, .47f), new Vector2(.52f, .53f));
            hint = demo.Label("", safe, new Vector2(.5f, .38f), new Vector2(.5f, .45f));
            hint.name = "Context interaction";
            hint.resizeTextForBestFit = false;
            if (house != null)
                input.BindContextPrompt(hint.gameObject);
            var background = SandboxInputDemo.CreateRect("Quest panel", safe, new Vector2(.29f, .31f), new Vector2(.71f, .73f));
            backdrop = background.gameObject;
            var image = backdrop.AddComponent<Image>();
            image.color = new Color(.04f, .06f, .07f, .96f);
            image.raycastTarget = false;
            panel = demo.Label("", background, new Vector2(.04f, house != null ? .26f : .04f), new Vector2(.96f, .96f));
            if (house != null)
            {
                supplyActions = SandboxInputDemo.CreateRect("Supply actions", background, new Vector2(.04f, .02f), new Vector2(.96f, .24f)).gameObject;
                var battery = SandboxInputDemo.CreateRect("Battery action", supplyActions.transform, Vector2.zero, new Vector2(.48f, 1f));
                var firstAid = SandboxInputDemo.CreateRect("First aid action", supplyActions.transform, new Vector2(.52f, 0f), Vector2.one);
                batteryButton = PauseButton(demo, battery, "Use battery", 0f, 1f);
                firstAidButton = PauseButton(demo, firstAid, "Use first aid", 0f, 1f);
                batteryButton.onClick.AddListener(() => house.UseSupply(HouseSupply.Kind.Battery));
                firstAidButton.onClick.AddListener(() => house.UseSupply(HouseSupply.Kind.FirstAid));
            }
        }

        private static Button PauseButton(SandboxInputDemo demo, Transform parent, string title, float bottom, float top)
        {
            var rect = SandboxInputDemo.CreateRect(title, parent, new Vector2(0, bottom), new Vector2(1, top));
            var image = rect.gameObject.AddComponent<Image>();
            image.color = new Color(.09f, .13f, .16f, .98f);
            demo.Label(title, rect, Vector2.zero, Vector2.one);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            return button;
        }

        private void UpdateStatus()
        {
            var lamp = interaction.Flashlight;
            var percent = new Vector3Int(Mathf.CeilToInt(vitals.Health), Mathf.CeilToInt(vitals.Stamina),
                Mathf.CeilToInt(lamp.Charge * 100f));
            bool open = objectiveDoor != null && objectiveDoor.IsOpen;
            string objective = vitals.IsDead ? "You died" : house != null ? house.Objective
                : open ? objectiveOpened : objectivePending;
            if (percent == lastPercent && open == lastDoorOpen && lamp.IsOn == lastBeamOn && objective == lastObjective)
                return;
            lastPercent = percent;
            lastDoorOpen = open;
            lastBeamOn = lamp.IsOn;
            lastObjective = objective;
            string battery = percent.z == 0 ? "Reserve" : $"{percent.z}%";
            string lightStatus = lamp.IsAvailable ? $"Flashlight {(lamp.IsOn ? "on" : "off")}   Battery {battery}" : "Flashlight missing";
            status.text = $"{objective}\nHealth {percent.x}   Stamina {percent.y}\n{lightStatus}";
        }

        private void LateUpdate()
        {
            UpdateStatus();
            if (!input.IsPaused && audioSettings != null && audioSettings.Visible) audioSettings.Close();
            pauseOptions.SetActive(input.IsPaused && (house == null || !house.Completed)
                && (audioSettings == null || !audioSettings.Visible));
            if (input.IsPaused)
            {
                motionLabel.text = rig.ReducedMotion ? "Reduced motion on" : "Reduced motion off";
                if (lightingLabel != null)
                    lightingLabel.text = lightingQuality.Low ? "Lighting: Low" : "Lighting: Standard";
                menuButton.interactable = ReturnToMenuRequested != null;
            }
            bool visible = interaction != null && interaction.isActiveAndEnabled && interaction.Available
                && !interaction.WorldInteractionBlocked;
            bool reading = visible && interaction.PanelText != null;
            backdrop.SetActive(reading);
            crosshair.enabled = visible && !reading;
            hint.text = visible && !reading && interaction.Hint != null
                ? (house != null ? "· " : "") + interaction.Hint
                : null;
            input.ContextSurface = visible && !reading ? interaction.HintSurface : null;
            hint.raycastTarget = house != null && input.ContextSurface != null;
            if (hint.text.Length != 0)
                hint.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, hint.preferredWidth + 24);
            if (reading)
                panel.text = interaction.PanelText;
            if (supplyActions != null)
            {
                supplyActions.SetActive(reading && interaction.InventoryOpen);
                if (supplyActions.activeSelf)
                {
                    batteryButton.interactable = house.CanUseSupply(HouseSupply.Kind.Battery);
                    firstAidButton.interactable = house.CanUseSupply(HouseSupply.Kind.FirstAid);
                }
            }
        }
    }
}
