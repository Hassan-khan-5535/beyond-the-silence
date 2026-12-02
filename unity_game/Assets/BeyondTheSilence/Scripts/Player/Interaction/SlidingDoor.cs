using UnityEngine;

namespace BeyondTheSilence.Player
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class SlidingDoor : InteractionTarget
    {
        [SerializeField] private string requiredKeyId;
        [SerializeField] private string lockedHint = "Locked";
        public bool IsOpen { get; private set; }

        private bool CanOpen(QuestInventory inventory) =>
            string.IsNullOrEmpty(requiredKeyId) || inventory.Contains(requiredKeyId);

        public override string Hint(PlayerInteraction user) =>
            IsOpen ? "Door open" : CanOpen(user.Inventory) ? "Open door" : lockedHint;

        public override string Use(PlayerInteraction user)
        {
            if (!IsOpen && CanOpen(user.Inventory))
            {
                // The shutter latches overhead, keeping the return path clear from both sides.
                transform.position += Vector3.up * GetComponent<BoxCollider>().bounds.size.y;
                IsOpen = true;
            }
            return null;
        }
    }
}
