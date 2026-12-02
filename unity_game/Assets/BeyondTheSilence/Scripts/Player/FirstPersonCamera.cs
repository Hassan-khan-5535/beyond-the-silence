using BeyondTheSilence.Input;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    [RequireComponent(typeof(Camera))]
    [DefaultExecutionOrder(105)]
    public sealed class FirstPersonCamera : MonoBehaviour
    {
        [SerializeField, Range(0.05f, 1f)] private float sensitivity = 0.35f;
        [SerializeField, Range(50f, 100f)] private float fieldOfView = 65f;
        [SerializeField, Range(30f, 89f)] private float pitchLimit = 80f;
        [SerializeField] private bool headBob;

        private const float EyeInset = 0.12f;
        private const float BobAmplitude = 0.018f;
        private const float BobStride = 0.85f;

        private PlayerController player;
        private Camera view;
        private float pitch;
        private float bobDistance;
        private float bobOffset;
        private Vector3 lastPosition;

        public float Sensitivity
        {
            get => sensitivity;
            set => sensitivity = Mathf.Clamp(value, 0.05f, 1f);
        }

        public float FieldOfView
        {
            get => fieldOfView;
            set
            {
                fieldOfView = Mathf.Clamp(value, 50f, 100f);
                if (view != null)
                    view.fieldOfView = fieldOfView;
            }
        }

        public bool HeadBob
        {
            get => headBob;
            set
            {
                headBob = value;
                if (!value)
                    bobDistance = bobOffset = 0f;
            }
        }

        private const string MotionPreference = "bts.reducedMotion";
        public bool ReducedMotion { get; private set; }

        public void SetReducedMotion(bool reduced)
        {
            ReducedMotion = reduced;
            if (reduced)
                bobOffset = bobDistance = 0f;
            PlayerPrefs.SetInt(MotionPreference, reduced ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void Awake()
        {
            ReducedMotion = PlayerPrefs.GetInt(MotionPreference, 0) != 0;
            view = GetComponent<Camera>();
            player = transform.parent != null ? transform.parent.GetComponent<PlayerController>() : null;
            if (player == null)
            {
                Debug.LogError("The first-person camera must be a direct child of the player.", this);
                enabled = false;
                return;
            }

            pitch = Mathf.Clamp(Mathf.DeltaAngle(0f, transform.localEulerAngles.x), -pitchLimit, pitchLimit);
            transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            view.fieldOfView = fieldOfView;
            lastPosition = player.transform.position;
        }

        private void Update()
        {
            var input = player.Input;
            if (!player.isActiveAndEnabled || input == null || !input.isActiveAndEnabled || input.IsPaused ||
                (input.Pressed & InputPress.Pause) != 0 || Time.timeScale == 0f)
                return;

            // LookDelta is a displacement for this frame, independent of delta time.
            var look = input.LookDelta * sensitivity;
            if (look == Vector2.zero)
                return;

            player.transform.Rotate(0f, look.x, 0f, Space.Self);
            pitch = Mathf.Clamp(pitch - look.y, -pitchLimit, pitchLimit);
            transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void LateUpdate()
        {
            if (!player.isActiveAndEnabled)
                return;

            var position = player.transform.position;
            var traveled = position - lastPosition;
            lastPosition = position;

            var input = player.Input;
            if (Time.timeScale == 0f || (input != null && input.IsPaused))
                return;

            if (headBob && !ReducedMotion)
            {
                traveled.y = 0f;
                var distance = traveled.magnitude;
                var target = 0f;
                if (player.IsGrounded && input != null && input.Move != Vector2.zero && distance > 0.0001f)
                {
                    bobDistance = Mathf.Repeat(bobDistance + distance, BobStride);
                    target = Mathf.Sin(bobDistance * (2f * Mathf.PI / BobStride)) * BobAmplitude;
                }
                bobOffset = Mathf.MoveTowards(bobOffset, target, 0.2f * Time.deltaTime);
            }
            else
            {
                bobDistance = bobOffset = 0f;
            }

            transform.localPosition = Vector3.up * (Mathf.Max(0.05f, player.CurrentHeight - EyeInset) + bobOffset);
        }
    }
}
