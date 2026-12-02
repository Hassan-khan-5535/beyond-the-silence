using System;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class PlayerVitals : MonoBehaviour
    {
        public float Health { get; private set; } = 100f;
        public float Stamina { get; private set; } = 100f;
        public bool Exhausted { get; private set; }
        public bool IsDead => Health == 0f;
        public event Action Died;

        public void ApplyDamage(float amount)
        {
            if (!(amount > 0f) || Time.timeScale == 0f || IsDead)
                return;
            Health = Mathf.Max(0f, Health - amount);
            if (IsDead)
            {
                GetComponent<PlayerController>().enabled = false;
                Died?.Invoke();
            }
        }

        internal void UpdateStamina(bool sprinting, bool sprintHeld, float dt)
        {
            Stamina = Mathf.MoveTowards(Stamina, sprinting ? 0f : 100f, (sprinting ? 20f : 12f) * dt);
            if (Stamina <= 0f)
                Exhausted = true;
            else if (!sprintHeld && Stamina >= 25f)
                Exhausted = false;
        }
    }
}
