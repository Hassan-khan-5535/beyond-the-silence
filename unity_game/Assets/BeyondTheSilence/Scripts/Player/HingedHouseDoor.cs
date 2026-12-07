using System;
using UnityEngine;
using UnityEngine.AI;

namespace BeyondTheSilence.Player
{
    public sealed class HingedHouseDoor : InteractionTarget
    {
        [SerializeField] private string stableId;
        [SerializeField] private BoxCollider leaf;
        [SerializeField] private NavMeshObstacle closedObstacle;
        [SerializeField] private float openAngle = 100f;
        [SerializeField] private bool swingEitherSide;
        private readonly Collider[] occupants = new Collider[16];
        private float angle;
        private float swingAngle;
        private bool opening;
        private bool blocked;
        private CharacterController actor;

        public bool IsOpen => Mathf.Abs(angle) >= Mathf.Abs(openAngle) - .1f;
        public bool Opening => opening;
        public event Action<bool> MotionStarted;

        private void Awake() => swingAngle = openAngle;

        public override string Hint(PlayerInteraction user) =>
            blocked ? "Step back to let the door swing" : opening ? "Close door" : "Open door";

        public override string Use(PlayerInteraction user)
        {
            actor = user.GetComponentInParent<CharacterController>();
            if (swingEitherSide && !opening && Mathf.Abs(angle) < .1f && actor != null)
                swingAngle = transform.parent.InverseTransformPoint(actor.transform.position).z < 0
                    ? -Mathf.Abs(openAngle)
                    : Mathf.Abs(openAngle);
            RequestOpen(!opening);
            return null;
        }

        public void RequestOpen(bool open)
        {
            if (opening == open) return;
            opening = open;
            blocked = false;
            MotionStarted?.Invoke(open);
            HouseAudio.World(this, open ? HouseCue.DoorOpen : HouseCue.DoorClose,
                leaf ? leaf.bounds.center : transform.position);
        }

        private void Update()
        {
            float target = opening ? swingAngle : 0;
            if (angle == target) return;

            float next = Mathf.MoveTowards(angle, target, 285 * Time.deltaTime);
            // Subdivide slow frames so a thin moving leaf cannot sweep through the capsule.
            while (angle != next)
            {
                float step = Mathf.MoveTowards(angle, next, 3);
                var rotation = Quaternion.Euler(0, step, 0);
                if (leaf != null && WouldBlock(rotation))
                {
                    if (!opening) RequestOpen(true);
                    else blocked = true;
                    break;
                }
                blocked = false;
                transform.localRotation = rotation;
                angle = step;
            }
            if (closedObstacle != null)
                closedObstacle.enabled = Mathf.Abs(angle) < 70;
        }

        private bool WouldBlock(Quaternion rotation)
        {
            var center = transform.parent.TransformPoint(transform.localPosition + rotation * leaf.center);
            var worldRotation = transform.parent.rotation * rotation;
            int count = Physics.OverlapBoxNonAlloc(center, leaf.size * .5f + Vector3.one * .04f,
                occupants, worldRotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if ((actor != null && occupants[i] == actor) || occupants[i] is CharacterController)
                    return true;
            return false;
        }
    }
}
