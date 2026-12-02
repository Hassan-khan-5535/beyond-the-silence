namespace BeyondTheSilence.Player
{
    public sealed class BatteryPickup : InteractionTarget
    {
        public override string Hint(PlayerInteraction user) =>
            user.Flashlight.Charge >= 1f ? "Flashlight battery full" : "Replace flashlight battery";

        public override string Use(PlayerInteraction user)
        {
            if (user.Flashlight.ReplaceBattery())
                gameObject.SetActive(false);
            return null;
        }
    }
}
