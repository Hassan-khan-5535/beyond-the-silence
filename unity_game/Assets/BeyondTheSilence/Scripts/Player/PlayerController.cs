using System;
using BeyondTheSilence.Input;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BeyondTheSilence.Player
{
    public enum PlayerGait { Walk, Sprint, Crouch }

    public readonly struct PlayerStep
    {
        public Vector3 Position { get; }
        public PlayerGait Gait { get; }
        public float NoiseStrength { get; }

        public PlayerStep(Vector3 position, PlayerGait gait)
        {
            Position = position;
            Gait = gait;
            NoiseStrength = gait switch
            {
                PlayerGait.Crouch => 0.2f,
                PlayerGait.Sprint => 1f,
                _ => 0.5f
            };
        }
    }

    [RequireComponent(typeof(CharacterController))]
    [DefaultExecutionOrder(100)]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerMovementSettings settings;
        [SerializeField] private MobileInputController input;
        [SerializeField] private LayerMask clearanceLayers = ~0;

        private readonly Collider[] clearanceHits = new Collider[16];
        private CharacterController capsule;
        private PlayerVitals vitals;
        private float verticalSpeed;
        private float stepDistance;
        private bool crouchRequested;

        public event Action<PlayerStep> Footstep;
        public event Action<PlayerStep> MovementNoise;

        public PlayerMovementSettings Settings => settings;
        public MobileInputController Input => input;
        public float CurrentHeight => capsule.height;
        public bool IsGrounded => capsule.isGrounded;
        public bool IsCrouched => CurrentHeight < settings.StandingHeight - 0.001f;

        private void Awake()
        {
            capsule = GetComponent<CharacterController>();
            vitals = GetComponent<PlayerVitals>();
            if (settings == null)
            {
                Debug.LogError("Assign player movement settings to the PlayerController prefab.", this);
                enabled = false;
                return;
            }

            capsule.height = settings.StandingHeight;
            capsule.radius = settings.Radius;
            capsule.skinWidth = settings.SkinWidth;
            capsule.slopeLimit = settings.SlopeLimit;
            capsule.stepOffset = settings.StepOffset;
            capsule.minMoveDistance = 0f;
            capsule.center = Vector3.up * (capsule.height * 0.5f);
        }

        // The Sandbox pause UI applies its input gate before the motor simulates.
        private void LateUpdate()
        {
            var dt = Time.deltaTime;
            if (input == null || !input.isActiveAndEnabled || input.IsPaused || dt <= 0f)
                return;

            if ((input.Pressed & InputPress.Crouch) != 0)
            {
                if (!crouchRequested)
                    crouchRequested = true;
                else if (HasHeadroom(settings.StandingHeight))
                    crouchRequested = false;
            }
            UpdateHeight(dt);

            var gait = crouchRequested || IsCrouched ? PlayerGait.Crouch :
                input.SprintHeld && (vitals == null || !vitals.Exhausted) ? PlayerGait.Sprint : PlayerGait.Walk;
            var speed = gait switch
            {
                PlayerGait.Crouch => settings.CrouchSpeed,
                PlayerGait.Sprint => settings.SprintSpeed,
                _ => settings.WalkSpeed
            };
            var move = Vector2.ClampMagnitude(input.Move, 1f);
            var horizontal = (transform.right * move.x + transform.forward * move.y) * speed;

            if (capsule.isGrounded)
                verticalSpeed = -2f;
            verticalSpeed = Mathf.Max(verticalSpeed - settings.Gravity * dt, -settings.TerminalFallSpeed);

            var start = transform.position;
            var flags = capsule.Move((horizontal + Vector3.up * verticalSpeed) * dt);
            if ((flags & CollisionFlags.Below) != 0)
                verticalSpeed = -2f;
            var distance = Vector3.ProjectOnPlane(transform.position - start, Vector3.up).magnitude;
            bool moving = move.sqrMagnitude > 0f && distance > 0.0001f;
            vitals?.UpdateStamina(moving && capsule.isGrounded && gait == PlayerGait.Sprint, input.SprintHeld, dt);
            PublishSteps(distance, gait, move.sqrMagnitude > 0f);
        }

        private void UpdateHeight(float dt)
        {
            var target = crouchRequested ? settings.CrouchingHeight : settings.StandingHeight;
            var rate = (settings.StandingHeight - settings.CrouchingHeight) / settings.CrouchDuration;
            var next = Mathf.MoveTowards(capsule.height, target, rate * dt);
            if (next == capsule.height)
                return;
            if (next > capsule.height && !HasHeadroom(next))
            {
                crouchRequested = true;
                return;
            }

            // The root stays at the feet throughout the transition.
            if (next < capsule.height)
            {
                capsule.height = next;
                capsule.center = Vector3.up * (next * 0.5f);
            }
            else
            {
                capsule.center = Vector3.up * (next * 0.5f);
                capsule.height = next;
            }
        }

        private bool HasHeadroom(float height)
        {
            if (height <= capsule.height)
                return true;

            // Inset the sides by the skin width while keeping the requested ceiling height.
            var radius = capsule.radius - capsule.skinWidth;
            var feet = transform.position;
            var from = feet + Vector3.up * (capsule.height - radius);
            var to = feet + Vector3.up * (height - radius);
            var count = gameObject.scene.GetPhysicsScene().OverlapCapsule(from, to, radius, clearanceHits,
                clearanceLayers, QueryTriggerInteraction.Ignore);
            if (count == clearanceHits.Length)
                return false;

            for (var index = 0; index < count; index++)
            {
                var hit = clearanceHits[index];
                if (hit == capsule || hit.transform.IsChildOf(transform) ||
                    Physics.GetIgnoreLayerCollision(gameObject.layer, hit.gameObject.layer) ||
                    Physics.GetIgnoreCollision(capsule, hit))
                    continue;
                return false;
            }
            return true;
        }

        private void PublishSteps(float traveled, PlayerGait gait, bool moving)
        {
            if (!capsule.isGrounded || !moving)
            {
                stepDistance = 0f;
                return;
            }
            if (traveled < 0.0001f)
                return;

            stepDistance += traveled;
            while (stepDistance >= settings.FootstepSpacing)
            {
                stepDistance -= settings.FootstepSpacing;
                var step = new PlayerStep(transform.position, gait);
                Footstep?.Invoke(step);
                MovementNoise?.Invoke(step);
            }
        }
    }
}
