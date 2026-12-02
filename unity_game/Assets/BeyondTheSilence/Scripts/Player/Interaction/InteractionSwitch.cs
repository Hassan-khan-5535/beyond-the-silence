using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class InteractionSwitch : InteractionTarget
    {
        public bool IsOn { get; private set; }
        public override string Hint(PlayerInteraction user) => IsOn ? "Switch on" : "Activate switch";
        public override string Use(PlayerInteraction user)
        {
            if (!IsOn)
            {
                transform.Rotate(0f, 0f, 45f);
                IsOn = true;
            }
            return null;
        }
    }
}
