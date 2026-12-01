using UnityEngine;

namespace BeyondTheSilence.Player
{
    [DefaultExecutionOrder(110)]
    public sealed class SandboxPlayerMarker : MonoBehaviour
    {
        [SerializeField] private PlayerController player;

        private void LateUpdate()
        {
            if (player == null || !player.isActiveAndEnabled)
                return;
            var height = player.CurrentHeight;
            var diameter = player.Settings.Radius * 2f;
            transform.localPosition = Vector3.up * (height * 0.5f);
            transform.localScale = new Vector3(diameter, height * 0.5f, diameter);
        }
    }
}
