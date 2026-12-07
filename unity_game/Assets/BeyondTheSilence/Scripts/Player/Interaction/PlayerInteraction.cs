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
        private Camera view;
        private readonly Ray[] tapRays = new Ray[9];
        private readonly RaycastHit[] surfaceHits = new RaycastHit[16];
        private static readonly Vector2[] TapOffsets =
        {
            Vector2.zero, Vector2.right, Vector2.left, Vector2.up, Vector2.down,
            new(.707f,.707f), new(-.707f,.707f), new(.707f,-.707f), new(-.707f,-.707f)
        };
        public QuestInventory Inventory { get; } = new();
        public string Hint { get; private set; }
        public string PanelText { get; private set; }
        public bool InventoryOpen { get; private set; }
        public bool Available { get; private set; }
        public bool WorldInteractionBlocked { get; set; }
        public Collider HintSurface { get; private set; }

        public CameraFlashlight Flashlight { get; private set; }

        private void Awake()
        {
            player = GetComponentInParent<PlayerController>();
            view = GetComponent<Camera>();
            Flashlight = GetComponent<CameraFlashlight>();
        }

        private void OnEnable()
        {
            if (player?.Input != null)
                player.Input.WorldTapReleased += CaptureTapRays;
        }

        private void OnDisable()
        {
            if (player?.Input != null)
                player.Input.WorldTapReleased -= CaptureTapRays;
        }

        private void CaptureTapRays(Vector2 point)
        {
            // Input events arrive before gameplay moves the camera for the next frame.
            float tolerance = Screen.safeArea.height * (10f / 540f);
            for (int i = 0; i < TapOffsets.Length; i++)
                tapRays[i] = ViewRay(point + TapOffsets[i] * tolerance);
        }

        private Ray ViewRay(Vector2 point) => new(transform.position, view.ScreenPointToRay(point).direction);

        private bool TargetAt(Ray ray, out RaycastHit hit, out InteractionTarget target)
        {
            target = null;
            if (!FirstSurface(ray, out hit))
                return false;
            target = hit.collider.GetComponentInParent<InteractionTarget>();
            return target != null && target.isActiveAndEnabled;
        }

        private bool FirstSurface(Ray ray, out RaycastHit hit)
        {
            const int layers = Physics.DefaultRaycastLayers;
            const QueryTriggerInteraction triggers = QueryTriggerInteraction.Ignore;
            if (!Physics.Raycast(ray, out hit, reach, layers, triggers))
                return false;
            if (!hit.collider.transform.IsChildOf(player.transform))
                return true;

            // Looking down can cross the rounded top of our own CharacterController.
            // Keep the nearest remaining surface, including furniture and other characters.
            int count = Physics.RaycastNonAlloc(ray, surfaceHits, reach, layers, triggers);
            var candidates = count < surfaceHits.Length ? surfaceHits : Physics.RaycastAll(ray, reach, layers, triggers);
            if (candidates != surfaceHits) count = candidates.Length;
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                var candidate = candidates[i];
                if (candidate.distance >= nearest || candidate.collider.transform.IsChildOf(player.transform)) continue;
                hit = candidate;
                nearest = candidate.distance;
            }
            return nearest < float.PositiveInfinity;
        }

        private void Execute(InteractionTarget target, Collider surface)
        {
            string note = target.Use(this, surface);
            if (!string.IsNullOrEmpty(note))
            {
                HouseAudio.World(this, HouseCue.Paper, surface.bounds.center);
                PanelText = note + "\n\nInteract to close";
            }
        }

        internal void RefreshInventory()
        {
            PanelText = InventoryOpen ? "Inventory\n" + Inventory.Listing() + "\n\nInventory to close" : null;
        }

        private void LateUpdate()
        {
            var input = player != null ? player.Input : null;
            Available = player != null && player.isActiveAndEnabled && input != null && input.isActiveAndEnabled
                && !input.IsPaused && Time.timeScale > 0 && (input.Pressed & InputPress.Pause) == 0;
            Hint = null;
            HintSurface = null;
            if (!Available || WorldInteractionBlocked)
                return;

            if ((input.Pressed & InputPress.Inventory) != 0)
            {
                InventoryOpen = !InventoryOpen;
                RefreshInventory();
                return;
            }
            bool interact = (input.Pressed & InputPress.Interact) != 0;
            if (PanelText != null)
            {
                if (interact && !InventoryOpen)
                    PanelText = null;
                return;
            }

            var aim = new Ray(transform.position, transform.forward);
            bool aimed = TargetAt(aim, out var hit, out var target);
            if (input.ContextTap != null)
            {
                if (aimed && hit.collider == input.ContextTap)
                    Execute(target, hit.collider);
            }
            else if (interact && aimed)
                Execute(target, hit.collider);
            else if (input.WorldTap.HasValue)
            {
                foreach (var tap in tapRays)
                {
                    if (!TargetAt(tap, out var touched, out var touchedTarget)) continue;
                    // The camera may have moved since the tap. Recheck the sampled surface now.
                    var direction = touched.point - transform.position;
                    if (!TargetAt(new Ray(transform.position, direction.normalized), out var confirmed, out _)
                        || confirmed.collider != touched.collider) continue;
                    Execute(touchedTarget, confirmed.collider);
                    break;
                }
            }
            if (aimed && target.isActiveAndEnabled && !WorldInteractionBlocked && PanelText == null)
            {
                Hint = target.Hint(this, hit.collider);
                HintSurface = string.IsNullOrEmpty(Hint) ? null : hit.collider;
            }
        }
    }
}
