using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class HouseFixture : InteractionTarget
    {
        public enum Kind { Flashlight, FuseBox, Diary, Keypad }
        [SerializeField] private Kind kind;
        [SerializeField] private HouseObjectives house;
        [SerializeField] private HouseFuseCover fuseCover;

        public override string Hint(PlayerInteraction user) => kind switch
        {
            Kind.Flashlight => "Take flashlight",
            Kind.FuseBox => house.PowerRestored ? "Power restored" : fuseCover != null && !fuseCover.Open
                ? "Open fuse box" : !user.Flashlight.IsAvailable ? "Find the flashlight by the entrance"
                : user.Inventory.Contains(HouseObjectives.FuseId) ? "Insert fuse" : "Find a replacement fuse",
            Kind.Diary => "Read diary",
            Kind.Keypad => !house.PowerRestored ? "Restore power first" : house.ExitUnlocked ? "Exit unlocked"
                : user.Inventory.Contains(HouseObjectives.DiaryId) ? "Use keypad" : "Find the diary for the code",
            _ => null
        };

        public override string Hint(PlayerInteraction user, Collider surface) =>
            kind == Kind.FuseBox && fuseCover != null && fuseCover.SlotExposed && !house.PowerRestored
                && user.Inventory.Contains(HouseObjectives.FuseId) && !fuseCover.IsSlot(surface)
                ? "Use the empty fuse slot" : Hint(user);

        public override string Use(PlayerInteraction user) => Use(user, null);

        public override string Use(PlayerInteraction user, Collider surface)
        {
            switch (kind)
            {
                case Kind.Flashlight:
                    user.Inventory.Collect(HouseObjectives.FlashlightId, "Flashlight");
                    user.Flashlight.SetAvailable(true);
                    gameObject.SetActive(false);
                    break;
                case Kind.FuseBox:
                    if (fuseCover != null && !fuseCover.Open)
                    {
                        fuseCover.OpenCover();
                        break;
                    }
                    if (fuseCover != null && (!fuseCover.SlotExposed || (surface != null && !fuseCover.IsSlot(surface))))
                        break;
                    if (!house.PowerRestored && user.Flashlight.IsAvailable && user.Inventory.Contains(HouseObjectives.FuseId))
                    {
                        fuseCover?.InsertFuse();
                        house.RestorePower();
                    }
                    break;
                case Kind.Diary:
                    user.Inventory.Collect(HouseObjectives.DiaryId, "Diary");
                    house.OpenDiary();
                    break;
                case Kind.Keypad:
                    if (house.PowerRestored && !house.ExitUnlocked && user.Inventory.Contains(HouseObjectives.DiaryId))
                        house.OpenKeypad(transform);
                    break;
            }
            return null;
        }
    }
}
