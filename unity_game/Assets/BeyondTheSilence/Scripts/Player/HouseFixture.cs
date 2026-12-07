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
                ? "Open fuse box" : house.FuseInstalled ? "Inspect breakers" : !user.Flashlight.IsAvailable ? "Find the flashlight by the entrance"
                : user.Inventory.Contains(HouseObjectives.FuseId) ? "Insert fuse" : "Find a replacement fuse",
            Kind.Diary => "Read diary",
            Kind.Keypad => !house.PowerRestored ? "Restore power first" : house.ExitUnlocked ? "Exit unlocked"
                : !user.Inventory.Contains(HouseObjectives.DiaryId) ? "Find the diary for the code"
                : house.HasPage ? "Use keypad" : "Find the missing diary page",
            _ => null
        };

        public override string Hint(PlayerInteraction user, Collider surface) =>
            kind == Kind.FuseBox && fuseCover != null && fuseCover.SlotExposed && !house.FuseInstalled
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
                    HouseAudio.World(this, HouseCue.Pickup);
                    gameObject.SetActive(false);
                    break;
                case Kind.FuseBox:
                    if (fuseCover != null && !fuseCover.Open)
                    {
                        fuseCover.OpenCover();
                        break;
                    }
                    if (house.FuseInstalled)
                    {
                        if (!house.PowerRestored) house.OpenBreakers();
                        break;
                    }
                    if (fuseCover != null && (!fuseCover.SlotExposed || (surface != null && !fuseCover.IsSlot(surface))))
                        break;
                    if (!house.PowerRestored && user.Flashlight.IsAvailable && user.Inventory.Contains(HouseObjectives.FuseId))
                    {
                        fuseCover?.InsertFuse();
                        house.InstallFuse();
                    }
                    break;
                case Kind.Diary:
                    user.Inventory.Collect(HouseObjectives.DiaryId, "Diary");
                    if (!house.DiaryOpen) HouseAudio.World(this, HouseCue.Paper);
                    house.OpenDiary();
                    break;
                case Kind.Keypad:
                    if (house.PowerRestored && !house.ExitUnlocked && house.HasPage && user.Inventory.Contains(HouseObjectives.DiaryId))
                        house.OpenKeypad(transform);
                    else if (!house.ExitUnlocked)
                        HouseAudio.World(this, HouseCue.DoorLocked);
                    break;
            }
            return null;
        }
    }
}
