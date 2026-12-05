using UnityEngine;

namespace BeyondTheSilence.Input
{
    internal enum TouchControl { Move, Look, Sprint, Crouch, Interact, Flashlight, Inventory, Pause, Context }

    internal sealed class MobileTouchTarget : MonoBehaviour
    {
        internal MobileInputController Controller { get; private set; }
        internal TouchControl Control { get; private set; }
        internal InputPress Press => Control switch
        {
            TouchControl.Crouch => InputPress.Crouch,
            TouchControl.Interact => InputPress.Interact,
            TouchControl.Flashlight => InputPress.Flashlight,
            TouchControl.Inventory => InputPress.Inventory,
            TouchControl.Pause => InputPress.Pause,
            _ => InputPress.None
        };

        internal void Bind(MobileInputController controller, TouchControl control)
        {
            Controller = controller;
            Control = control;
        }

        internal Vector2 ReadJoystick(Vector2 position)
        {
            var rect = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, position, null, out var local))
                return Vector2.zero;
            var radius = Mathf.Min(rect.rect.width, rect.rect.height) * 0.36f;
            return radius > 0 ? Vector2.ClampMagnitude((local - rect.rect.center) / radius, 1) : Vector2.zero;
        }

        private void OnDisable()
        {
            if (Controller != null)
                Controller.CancelTarget(this);
        }
    }
}
