using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class ReadableNote : InteractionTarget
    {
        [SerializeField, TextArea] private string text;
        public override string Hint(PlayerInteraction user) => "Read note";
        public override string Use(PlayerInteraction user) => text;
    }
}
