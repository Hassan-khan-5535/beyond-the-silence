using System;
using BeyondTheSilence.Input;
using UnityEngine;
using UnityEngine.UI;

namespace BeyondTheSilence.Player
{
    internal sealed class HouseAudioSettingsPanel
    {
        private readonly GameObject panel;
        private readonly GameObject credits;
        private readonly Slider[] sliders;
        private readonly HouseAudio audio;

        internal HouseAudioSettingsPanel(SandboxInputDemo demo, HouseAudio audio)
        {
            this.audio = audio;
            var rect = SandboxInputDemo.CreateRect("Audio settings", demo.SafeArea, new Vector2(.21f,.12f), new Vector2(.79f,.88f));
            panel = rect.gameObject;
            panel.AddComponent<Image>().color = new Color(.045f,.054f,.065f,.98f);
            demo.Label("Audio", rect, new Vector2(.07f,.87f), new Vector2(.93f,.98f));

            var buses = (HouseAudioBus[])Enum.GetValues(typeof(HouseAudioBus));
            sliders = new Slider[buses.Length];
            foreach (var bus in buses)
            {
                float top = .86f - .095f * (int)bus;
                var label = demo.Label(bus.ToString(), rect, new Vector2(.09f,top-.084f), new Vector2(.34f,top));
                label.alignment = TextAnchor.MiddleLeft;
                label.raycastTarget = false;
                sliders[(int)bus] = AddSlider(rect, bus, top);
            }

            var notice = SandboxInputDemo.CreateRect("Audio credits", demo.SafeArea, new Vector2(.12f,.09f), new Vector2(.88f,.91f));
            credits = notice.gameObject;
            credits.AddComponent<Image>().color = new Color(.045f,.054f,.065f,.99f);
            var text = demo.Label(audio.Credits, notice, new Vector2(.055f,.19f), new Vector2(.945f,.96f));
            text.alignment = TextAnchor.MiddleLeft;
            text.raycastTarget = false;
            Button(demo, notice, "Back to audio", new Vector2(.35f,.04f), new Vector2(.65f,.16f), Open);
            Button(demo, rect, "Audio credits", new Vector2(.09f,.04f), new Vector2(.43f,.16f), () =>
            {
                panel.SetActive(false);
                credits.SetActive(true);
            });
            Button(demo, rect, "Back", new Vector2(.59f,.04f), new Vector2(.91f,.16f), Close);
            panel.SetActive(false);
            credits.SetActive(false);
        }

        internal bool Visible => panel.activeSelf || credits.activeSelf;

        internal void Open()
        {
            credits.SetActive(false);
            panel.SetActive(true);
            for (int i = 0; i < sliders.Length; i++)
                sliders[i].SetValueWithoutNotify(audio.GetVolume((HouseAudioBus)i));
        }

        internal void Close()
        {
            if (Visible) audio.SaveVolumes();
            panel.SetActive(false);
            credits.SetActive(false);
        }

        private Slider AddSlider(RectTransform root, HouseAudioBus bus, float top)
        {
            var bar = SandboxInputDemo.CreateRect(bus + " volume", root, new Vector2(.37f,top-.075f), new Vector2(.90f,top-.012f));
            var track = bar.gameObject.AddComponent<Image>();
            track.color = new Color(.18f,.21f,.25f);
            var slider = bar.gameObject.AddComponent<Slider>();
            var inset = SandboxInputDemo.CreateRect("Handle area", bar, new Vector2(.045f,0), new Vector2(.955f,1));
            var knob = SandboxInputDemo.CreateRect("Handle", inset, Vector2.zero, new Vector2(0,1));
            knob.sizeDelta = new Vector2(31,0);
            var face = knob.gameObject.AddComponent<Image>();
            face.color = new Color(.70f,.79f,.84f);
            slider.handleRect = knob;
            slider.targetGraphic = face;
            slider.onValueChanged.AddListener(value => audio.SetVolume(bus, value));
            return slider;
        }

        private static void Button(SandboxInputDemo demo, Transform parent, string title, Vector2 min, Vector2 max, Action invoke)
        {
            var rect = SandboxInputDemo.CreateRect(title, parent, min, max);
            var face = rect.gameObject.AddComponent<Image>();
            face.color = new Color(.16f,.20f,.24f);
            demo.Label(title, rect, Vector2.zero, Vector2.one).raycastTarget = false;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.onClick.AddListener(() => invoke());
        }
    }
}
