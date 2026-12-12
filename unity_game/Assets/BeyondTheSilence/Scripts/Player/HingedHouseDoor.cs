using System;
using UnityEngine;
using UnityEngine.AI;

namespace BeyondTheSilence.Player
{
    public sealed class HingedHouseDoor : InteractionTarget
    {
        internal enum ScareResult { Idle, Moving, Arrived, Blocked }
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
        private bool previousOpening;
        internal ScareResult ScareMotion { get; private set; }
        internal Vector3 SoundPosition => leaf.bounds.center;

        public bool IsOpen => Mathf.Abs(angle) >= Mathf.Abs(openAngle) - .1f;
        public bool IsClosed => !opening && Mathf.Abs(angle) < .1f;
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
            if (ScareMotion == ScareResult.Moving) ScareMotion = ScareResult.Blocked;
            if (opening == open) return;
            opening = open;
            blocked = false;
            MotionStarted?.Invoke(open);
            HouseAudio.World(this, open ? HouseCue.DoorOpen : HouseCue.DoorClose,
                leaf ? leaf.bounds.center : transform.position);
        }

        internal bool CanScareStart(bool open) => isActiveAndEnabled && leaf && ScareMotion != ScareResult.Moving &&
            (open ? IsClosed : Mathf.Abs(angle) >= 2f);

        private bool CanScareMove(bool open)
        {
            if (!CanScareStart(open)) return false;
            float target = open ? openAngle : 0;
            float cursor = angle;
            do
            {
                cursor = Mathf.MoveTowards(cursor, target, 9);
                if (WouldBlock(Quaternion.Euler(0, cursor, 0), .12f)) return false;
            } while (cursor != target);
            return true;
        }

        internal bool TryScareMove(bool open)
        {
            if (!CanScareMove(open)) return false;
            previousOpening = opening || !IsClosed;
            if (open) swingAngle = openAngle;
            opening = open;
            blocked = false;
            ScareMotion = ScareResult.Moving;
            MotionStarted?.Invoke(open);
            return true;
        }

        internal void CancelScareMove()
        {
            if (ScareMotion != ScareResult.Moving) return;
            ScareMotion = ScareResult.Blocked;
            opening = previousOpening;
        }

        private void Update()
        {
            float target = opening ? swingAngle : 0;
            if (angle == target) return;

            bool supernatural = ScareMotion == ScareResult.Moving;
            float speed = supernatural ? (opening ? 120f : 680f) : 285f;
            float next = Mathf.MoveTowards(angle, target, speed * Time.deltaTime);
            // Subdivide slow frames so a thin moving leaf cannot sweep through the capsule.
            while (angle != next)
            {
                float step = Mathf.MoveTowards(angle, next, 3);
                var rotation = Quaternion.Euler(0, step, 0);
                if (leaf != null && WouldBlock(rotation))
                {
                    if (supernatural) CancelScareMove();
                    else if (!opening) RequestOpen(true);
                    else blocked = true;
                    break;
                }
                blocked = false;
                transform.localRotation = rotation;
                angle = step;
            }
            if (closedObstacle != null)
                closedObstacle.enabled = Mathf.Abs(angle) < 70;
            if (supernatural && ScareMotion == ScareResult.Moving && angle == target)
                ScareMotion = ScareResult.Arrived;
        }

        private bool WouldBlock(Quaternion rotation, float margin = .04f)
        {
            var center = transform.parent.TransformPoint(transform.localPosition + rotation * leaf.center);
            var worldRotation = transform.parent.rotation * rotation;
            int count = Physics.OverlapBoxNonAlloc(center, leaf.size * .5f + Vector3.one * margin,
                occupants, worldRotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (count == occupants.Length) return true;
            for (int i = 0; i < count; i++)
                if ((actor != null && occupants[i] == actor) || occupants[i] is CharacterController)
                    return true;
            return false;
        }
    }
}
