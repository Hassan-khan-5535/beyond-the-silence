using UnityEngine;

namespace BeyondTheSilence.Player
{
    public abstract class InteractionTarget : MonoBehaviour
    {
        public abstract string Hint(PlayerInteraction user);
        public virtual string Hint(PlayerInteraction user, Collider surface) => Hint(user);
        // Return note text when the interaction opens a readable panel.
        public abstract string Use(PlayerInteraction user);
        public virtual string Use(PlayerInteraction user, Collider surface) => Use(user);

        // Pickups and flat fixtures share one fit for the visible model and its selection collider.
        public void SeatOn(Vector3 surface)
        {
            var box = GetComponent<BoxCollider>();
            var renderers = GetComponentsInChildren<Renderer>();
            bool found = false;
            Bounds visual = default;
            foreach (var renderer in renderers)
            {
                if (!renderer.enabled) continue;
                if (found) visual.Encapsulate(renderer.bounds);
                else
                {
                    visual = renderer.bounds;
                    found = true;
                }
            }
            if (!found || box == null) return;
            var delta = surface - new Vector3(visual.center.x, visual.min.y, visual.center.z);
            transform.position += delta + Vector3.up * .003f;
            visual.center += delta + Vector3.up * .003f;
            var interaction = new Bounds(visual.center, visual.size);
            interaction.Expand(new Vector3(.035f, .04f, .035f));
            interaction.SetMinMax(new Vector3(interaction.min.x, surface.y + .002f, interaction.min.z), interaction.max);
            Bounds local = new(transform.InverseTransformPoint(interaction.min), Vector3.zero);
            for (int corner = 1; corner < 8; corner++)
            {
                var point = new Vector3(
                    (corner & 1) == 0 ? interaction.min.x : interaction.max.x,
                    (corner & 2) == 0 ? interaction.min.y : interaction.max.y,
                    (corner & 4) == 0 ? interaction.min.z : interaction.max.z);
                local.Encapsulate(transform.InverseTransformPoint(point));
            }
            box.center = local.center;
            box.size = local.size;
        }
    }
}
