using BeyondTheSilence.Input;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    [RequireComponent(typeof(Camera))]
    [DefaultExecutionOrder(110)]
    public sealed class PlayerInteraction : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float reach = 2.5f;
        private PlayerController player;
        public QuestInventory Inventory { get; } = new();
        public string Hint { get; private set; }
        public string PanelText { get; private set; }
        public bool InventoryOpen { get; private set; }
        public bool Available { get; private set; }
        public bool WorldInteractionBlocked { get; set; }

        public CameraFlashlight Flashlight { get; private set; }

        private void Awake()
        {
            player = GetComponentInParent<PlayerController>();
            Flashlight = GetComponent<CameraFlashlight>();
        }

        private void LateUpdate()
        {
            var input = player != null ? player.Input : null;
            Available = player != null && player.isActiveAndEnabled && input != null && input.isActiveAndEnabled
                && !input.IsPaused && Time.timeScale > 0 && (input.Pressed & InputPress.Pause) == 0;
            Hint = null;
            if (!Available || WorldInteractionBlocked)
                return;

            if ((input.Pressed & InputPress.Inventory) != 0)
            {
                InventoryOpen = !InventoryOpen;
                PanelText = InventoryOpen ? "Quest items\n" + Inventory.Listing() + "\n\nInventory to close" : null;
                return;
            }
            bool interact = (input.Pressed & InputPress.Interact) != 0;
            if (PanelText != null)
            {
                if (interact && !InventoryOpen)
                    PanelText = null;
                return;
            }

            // Only the nearest solid surface can supply a target. Scenery blocks the ray.
            if (!Physics.Raycast(transform.position, transform.forward, out var hit, reach,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                return;
            var target = hit.collider.GetComponentInParent<InteractionTarget>();
            if (target == null || !target.isActiveAndEnabled)
                return;
            if (interact)
            {
                string note = target.Use(this);
                if (!string.IsNullOrEmpty(note))
                    PanelText = note + "\n\nInteract to close";
            }
            if (target.isActiveAndEnabled && PanelText == null)
                Hint = target.Hint(this);
        }
    }
}
