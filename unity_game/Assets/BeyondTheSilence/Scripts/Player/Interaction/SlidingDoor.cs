using UnityEngine;

namespace BeyondTheSilence.Player
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class SlidingDoor : InteractionTarget
    {
        [SerializeField] private string requiredKeyId;
        [SerializeField] private string lockedHint = "Locked";
        [SerializeField] private HouseObjectives powerGate;
        [SerializeField] private HouseObjectives keypadGate;
        public bool IsOpen { get; private set; }

        private bool CanOpen(QuestInventory inventory) =>
            (powerGate == null || powerGate.PowerRestored)
            && (keypadGate == null || keypadGate.ExitUnlocked)
            && (string.IsNullOrEmpty(requiredKeyId) || inventory.Contains(requiredKeyId));

        public override string Hint(PlayerInteraction user) =>
            IsOpen ? "Door open" : powerGate != null && !powerGate.PowerRestored ? "Restore power first"
            : CanOpen(user.Inventory) ? "Open door" : lockedHint;

        public override string Use(PlayerInteraction user)
        {
            if (IsOpen) return null;
            var origin = GetComponent<BoxCollider>().bounds.center;
            if (CanOpen(user.Inventory))
            {
                if (!string.IsNullOrEmpty(requiredKeyId)) HouseAudio.World(this, HouseCue.KeyUnlock, origin);
                HouseAudio.World(this, keypadGate != null ? HouseCue.Exit : HouseCue.DoorOpen, origin);
                // The shutter latches overhead, keeping the return path clear from both sides.
                transform.position += Vector3.up * GetComponent<BoxCollider>().bounds.size.y;
                IsOpen = true;
            }
            else
                HouseAudio.World(this, HouseCue.DoorLocked, origin);
            return null;
        }
    }
}
