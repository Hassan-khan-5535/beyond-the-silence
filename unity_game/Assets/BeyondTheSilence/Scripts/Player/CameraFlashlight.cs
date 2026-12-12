using BeyondTheSilence.Input;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    [RequireComponent(typeof(Light))]
    [DefaultExecutionOrder(108)]
    public sealed class CameraFlashlight : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float batterySeconds = 120f;
        [SerializeField, Min(4.5f)] private float fullRange = 12f;
        [SerializeField, Min(0f)] private float fullIntensity = 7f;
        [SerializeField, Min(0f)] private float reserveIntensity = 3f;
        private PlayerController player;
        private Light beam;
        public float Charge { get; private set; } = 1f;
        public bool IsOn => beam.enabled;
        public bool IsAvailable { get; private set; } = true;
        public float BatteryConsumption { get; internal set; } = 1f;

        public void SetAvailable(bool available)
        {
            IsAvailable = available;
            if (!available)
                beam.enabled = false;
        }

        private void Awake()
        {
            beam = GetComponent<Light>();
            player = GetComponentInParent<PlayerController>();
            SetOutput();
        }

        private void LateUpdate()
        {
            var input = player.Input;
            if (!IsAvailable || !player.isActiveAndEnabled || input == null || !input.isActiveAndEnabled ||
                input.IsPaused || Time.timeScale <= 0f)
                return;
            if ((input.Pressed & InputPress.Flashlight) != 0)
            {
                beam.enabled = !beam.enabled;
                HouseAudio.Local(this, beam.enabled ? HouseCue.FlashlightOn : HouseCue.FlashlightOff);
            }
            if (beam.enabled && Charge > 0f)
            {
                Charge = Mathf.Max(0f, Charge - Time.deltaTime * BatteryConsumption / batterySeconds);
                if (Charge == 0f)
                    SetOutput();
            }
        }

        public bool ReplaceBattery()
        {
            if (Charge >= 1f)
                return false;
            Charge = 1f;
            SetOutput();
            return true;
        }

        private void SetOutput()
        {
            // Reserve power always illuminates beyond the interaction reach.
            beam.range = Charge > 0f ? fullRange : 4.5f;
            beam.intensity = Charge > 0f ? fullIntensity : reserveIntensity;
        }
    }
}
