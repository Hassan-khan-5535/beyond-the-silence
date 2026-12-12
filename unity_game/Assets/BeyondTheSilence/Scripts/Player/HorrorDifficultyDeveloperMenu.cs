using BeyondTheSilence.Input;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BeyondTheSilence.Player
{
    internal sealed class HorrorDifficultyDeveloperMenu : MonoBehaviour
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private const string Preference = "bts.house.developerDifficulty";
        internal static HouseDifficulty NextDifficulty =>
            DifficultyConfig.FromIdentifier(PlayerPrefs.GetString(Preference, "medium"));

        private static readonly string[] Names = { "Easy", "Medium", "Hard", "Extra Hard" };
        private static readonly string[] CueNames = { "Door slam", "Door movement", "Knocking", "Footsteps", "Whisper",
            "Flicker", "Blackout", "Moving decoration", "Basement metal", "Silhouette" };
        private static readonly Color ButtonColor = new(.12f, .18f, .22f, .96f);
        private static readonly Color SelectedColor = new(.12f, .37f, .39f, 1);
        [SerializeField] private PlayerController player;
        private GameObject menu, profiles, diagnostics;
        private readonly Button[] choices = new Button[Names.Length];
        private Text activeLabel, selected, diagnosticsText;
        private HorrorDirector director;
        private float nextRefresh;
        private bool loading;

        private void Start()
        {
            var demo = player.Input.GetComponent<SandboxInputDemo>();
            director = GetComponent<HorrorDirector>();
            var root = SandboxInputDemo.CreateRect("Developer settings", demo.SafeArea,
                Vector2.zero, Vector2.one);
            menu = root.gameObject;
            var list = SandboxInputDemo.CreateRect("Difficulty profiles", root, new Vector2(.025f, .26f), new Vector2(.255f, .855f));
            profiles = list.gameObject;
            Button(root, "Developer difficulty", new Vector2(.025f, .87f), new Vector2(.245f, .975f), () =>
            {
                diagnostics.SetActive(false);
                profiles.SetActive(!profiles.activeSelf);
                Refresh();
            });
            Button(root, "Horror diagnostics", new Vector2(.255f, .87f), new Vector2(.43f, .975f), () =>
            {
                profiles.SetActive(false);
                diagnostics.SetActive(!diagnostics.activeSelf);
                RefreshDiagnostics();
            });
            activeLabel = demo.Label("", list, new Vector2(0, .9f), Vector2.one);
            selected = demo.Label("", list, new Vector2(0, .80f), new Vector2(1, .90f));
            demo.Label("Changes apply to a new run", list, new Vector2(0, .71f), new Vector2(1, .80f));
            Refresh();
            for (int i = 0; i < Names.Length; i++)
            {
                var choice = (HouseDifficulty)i;
                float bottom = .59f - i * .118f;
                choices[i] = Button(list, Names[i], new Vector2(0, bottom), new Vector2(1, bottom + .105f), () =>
                {
                    PlayerPrefs.SetString(Preference, DifficultyConfig.Identifier(choice));
                    PlayerPrefs.Save();
                    Refresh();
                });
            }
            Refresh();
            Button(list, "Start new test run", Vector2.zero, new Vector2(1, .20f), () =>
            {
                if (loading || !player.Input.IsPaused) return;
                loading = true;
                SceneManager.LoadSceneAsync(gameObject.scene.buildIndex);
            });

            var debug = SandboxInputDemo.CreateRect("Horror test controls", root,
                new Vector2(.025f, .16f), new Vector2(.66f, .85f));
            diagnostics = debug.gameObject;
            debug.gameObject.AddComponent<Image>().color = new Color(.035f, .06f, .075f, .98f);
            diagnosticsText = demo.Label("", debug, new Vector2(.045f, .45f), new Vector2(.965f, .98f));
            diagnosticsText.alignment = TextAnchor.MiddleLeft;
            for (int index = 0; index < CueNames.Length; index++)
            {
                var cue = (HorrorEventKind)index;
                float bottom = .355f - index / 2 * .082f;
                float left = .035f + index % 2 * .49f;
                Button(debug, CueNames[index], new Vector2(left, bottom), new Vector2(left + .45f, bottom + .072f), () =>
                {
                    director.QueuePreview(cue);
                    RefreshDiagnostics();
                });
            }
            diagnostics.SetActive(false);
            profiles.SetActive(false);
            menu.SetActive(false);

            Button Button(RectTransform parent, string label, Vector2 min, Vector2 max, System.Action action)
            {
                var rect = SandboxInputDemo.CreateRect(label, parent, min, max);
                var image = rect.gameObject.AddComponent<Image>();
                image.color = ButtonColor;
                demo.Label(label, rect, Vector2.zero, Vector2.one);
                var button = rect.gameObject.AddComponent<Button>();
                button.targetGraphic = image;
                button.onClick.AddListener(() => action());
                return button;
            }
        }

        private void Refresh()
        {
            int selection = (int)NextDifficulty;
            activeLabel.text = "Active: " + Names[(int)director.Difficulty.Difficulty];
            selected.text = "Next run: " + Names[selection];
            for (int i = 0; i < choices.Length; i++)
            {
                if (!choices[i]) continue;
                choices[i].image.color = i == selection ? SelectedColor : ButtonColor;
                choices[i].GetComponentInChildren<Text>().text = i == selection ? Names[i] + " [Selected]" : Names[i];
            }
        }

        private void RefreshDiagnostics()
        {
            nextRefresh = Time.unscaledTime + .25f;
            diagnosticsText.text = $"Active {Names[(int)director.Difficulty.Difficulty]}  |  Next {Names[(int)NextDifficulty]}\n" +
                director.GetDiagnostics();
        }

        private void Update()
        {
            bool paused = player.Input.IsPaused;
            if (paused != menu.activeSelf)
            {
                if (paused) menu.transform.SetAsLastSibling();
                else
                {
                    profiles.SetActive(false);
                    diagnostics.SetActive(false);
                }
                menu.SetActive(paused);
            }
            if (diagnostics.activeInHierarchy && Time.unscaledTime >= nextRefresh)
                RefreshDiagnostics();
        }
#else
        internal const HouseDifficulty NextDifficulty = HouseDifficulty.Medium;
#endif
    }
}
