using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace BeyondTheSilence.Player
{
    public sealed class HouseLightingQuality : MonoBehaviour
    {
        private const string Preference = "bts.house.lowLighting";
        private UniversalRenderPipelineAsset pipeline;
        private float originalRenderScale;
        public bool Low { get; private set; }

        private void Awake()
        {
            pipeline = UniversalRenderPipeline.asset;
            if (pipeline != null)
                originalRenderScale = pipeline.renderScale;
            Apply(PlayerPrefs.GetInt(Preference, 0) != 0);
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
            // Three-finger gameplay gestures should not open Unity's development overlay.
            UnityEngine.Rendering.DebugManager.instance.enableRuntimeUI = false;
#endif
        }

        private void OnDestroy()
        {
            if (pipeline != null)
                pipeline.renderScale = originalRenderScale;
        }

        public void Toggle()
        {
            Apply(!Low);
            PlayerPrefs.SetInt(Preference, Low ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void Apply(bool low)
        {
            Low = low;
            if (pipeline != null)
                pipeline.renderScale = low ? originalRenderScale * .8f : originalRenderScale;
        }
    }
}
