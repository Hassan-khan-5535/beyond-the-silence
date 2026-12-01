using UnityEngine;

namespace BeyondTheSilence.Player
{
    [CreateAssetMenu(menuName = "Beyond the Silence/Player Movement Settings")]
    public sealed class PlayerMovementSettings : ScriptableObject
    {
        [SerializeField, Min(0.01f)] private float walkSpeed = 2.8f;
        [SerializeField, Min(0.01f)] private float sprintSpeed = 5f;
        [SerializeField, Min(0.01f)] private float crouchSpeed = 1.4f;
        [SerializeField, Min(0.01f)] private float gravity = 20f;
        [SerializeField, Min(0.01f)] private float terminalFallSpeed = 28f;
        [SerializeField, Min(0.05f)] private float radius = 0.32f;
        [SerializeField, Min(0.1f)] private float standingHeight = 1.8f;
        [SerializeField, Min(0.1f)] private float crouchingHeight = 1.1f;
        [SerializeField, Min(0.01f)] private float crouchDuration = 0.22f;
        [SerializeField, Min(0f)] private float stepOffset = 0.28f;
        [SerializeField, Range(0f, 89f)] private float slopeLimit = 45f;
        [SerializeField, Min(0.01f)] private float skinWidth = 0.04f;
        [SerializeField, Min(0.1f)] private float footstepSpacing = 1.2f;

        public float WalkSpeed => walkSpeed;
        public float SprintSpeed => sprintSpeed;
        public float CrouchSpeed => crouchSpeed;
        public float Gravity => gravity;
        public float TerminalFallSpeed => terminalFallSpeed;
        public float Radius => radius;
        public float StandingHeight => standingHeight;
        public float CrouchingHeight => crouchingHeight;
        public float CrouchDuration => crouchDuration;
        public float StepOffset => stepOffset;
        public float SlopeLimit => slopeLimit;
        public float SkinWidth => skinWidth;
        public float FootstepSpacing => footstepSpacing;

        private void OnValidate()
        {
            walkSpeed = Mathf.Max(0.01f, walkSpeed);
            sprintSpeed = Mathf.Max(walkSpeed, sprintSpeed);
            crouchSpeed = Mathf.Clamp(crouchSpeed, 0.01f, walkSpeed);
            gravity = Mathf.Max(0.01f, gravity);
            terminalFallSpeed = Mathf.Max(0.01f, terminalFallSpeed);
            radius = Mathf.Max(0.05f, radius);
            standingHeight = Mathf.Max(radius * 2f + 0.01f, standingHeight);
            crouchingHeight = Mathf.Clamp(crouchingHeight, radius * 2f, standingHeight - 0.01f);
            crouchDuration = Mathf.Max(0.01f, crouchDuration);
            stepOffset = Mathf.Clamp(stepOffset, 0f, crouchingHeight);
            slopeLimit = Mathf.Clamp(slopeLimit, 0f, 89f);
            skinWidth = Mathf.Clamp(skinWidth, 0.01f, radius * 0.5f);
            footstepSpacing = Mathf.Max(0.1f, footstepSpacing);
        }
    }
}
