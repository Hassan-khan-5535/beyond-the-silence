using System;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class HouseCompartment : InteractionTarget
    {
        [SerializeField] private string stableId;
        [SerializeField] private Transform panel;
        [SerializeField] private GameObject page;
        public bool Open { get; private set; }
        public event Action Opened;

        public override string Hint(PlayerInteraction user) => Open ? "False panel open"
            : user.Inventory.Contains(HouseObjectives.CompartmentKeyId) ? "Unlock false panel" : "Find the small panel key in the study";

        public override string Use(PlayerInteraction user)
        {
            if (Open || !user.Inventory.Contains(HouseObjectives.CompartmentKeyId)) return null;
            Open = true;
            page.SetActive(true);
            enabled = true;
            Opened?.Invoke();
            HouseAudio.World(this, HouseCue.KeyUnlock, panel.position);
            HouseAudio.World(this, HouseCue.DrawerOpen, panel.position);
            return null;
        }

        private void Awake() => enabled = true;

        private void Update()
        {
            if (!Open) return;
            panel.localRotation = Quaternion.RotateTowards(panel.localRotation, Quaternion.Euler(0, 92f, 0), 320f * Time.deltaTime);
        }
    }
}
