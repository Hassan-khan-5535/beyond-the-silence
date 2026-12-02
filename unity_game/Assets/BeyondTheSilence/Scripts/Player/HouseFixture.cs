using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class HouseFixture : InteractionTarget
    {
        public enum Kind { Flashlight, FuseBox, Diary, Keypad }
        [SerializeField] private Kind kind;
        [SerializeField] private HouseObjectives house;

        public override string Hint(PlayerInteraction user) => kind switch
        {
            Kind.Flashlight => "Take flashlight",
            Kind.FuseBox => house.PowerRestored ? "Power restored" : !user.Flashlight.IsAvailable
                ? "Find the flashlight by the entrance" : user.Inventory.Contains(HouseObjectives.FuseId)
                ? "Install fuse" : "Find a replacement fuse",
            Kind.Diary => "Read diary",
            Kind.Keypad => !house.PowerRestored ? "Restore power first" : house.ExitUnlocked ? "Exit unlocked"
                : user.Inventory.Contains(HouseObjectives.DiaryId) ? "Use keypad" : "Find the diary for the code",
            _ => null
        };

        public override string Use(PlayerInteraction user)
        {
            switch (kind)
            {
                case Kind.Flashlight:
                    user.Inventory.Collect(HouseObjectives.FlashlightId, "Flashlight");
                    user.Flashlight.SetAvailable(true);
                    gameObject.SetActive(false);
                    break;
                case Kind.FuseBox:
                    if (user.Flashlight.IsAvailable && user.Inventory.Contains(HouseObjectives.FuseId))
                        house.RestorePower();
                    break;
                case Kind.Diary:
                    user.Inventory.Collect(HouseObjectives.DiaryId, "Diary");
                    return HouseObjectives.DiaryClue;
                case Kind.Keypad:
                    if (house.PowerRestored && !house.ExitUnlocked && user.Inventory.Contains(HouseObjectives.DiaryId))
                        house.OpenKeypad(transform);
                    break;
            }
            return null;
        }
    }
}
