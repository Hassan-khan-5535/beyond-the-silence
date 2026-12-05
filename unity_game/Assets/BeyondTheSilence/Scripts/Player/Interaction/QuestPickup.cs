using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class QuestPickup : InteractionTarget
    {
        [SerializeField] private string stableId;
        [SerializeField] private string displayName;
        private string hint;
        public bool Collected { get; private set; }

        private void Awake() => hint = "Collect " + displayName;
        public override string Hint(PlayerInteraction user) => hint;

        public override string Use(PlayerInteraction user)
        {
            if (user.Inventory.Collect(stableId, displayName) || user.Inventory.Contains(stableId))
            {
                Collected = true;
                gameObject.SetActive(false);
            }
            return null;
        }
    }
}
