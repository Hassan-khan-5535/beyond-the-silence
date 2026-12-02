using UnityEngine;

namespace BeyondTheSilence.Player
{
    public abstract class InteractionTarget : MonoBehaviour
    {
        public abstract string Hint(PlayerInteraction user);
        // Return note text when the interaction opens a readable panel.
        public abstract string Use(PlayerInteraction user);
    }
}
