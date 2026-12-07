using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class HouseNote : InteractionTarget
    {
        public enum Kind { Story, StudyClue, BreakerClue, CompartmentClue, MissingPage }

        [SerializeField] private string stableId;
        [SerializeField] private Kind kind;
        [SerializeField] private HouseObjectives house;
        [SerializeField, TextArea] private string message;

        public override string Hint(PlayerInteraction user) => kind switch
        {
            Kind.Story => "Read letter (optional)",
            Kind.MissingPage => "Read loose diary page",
            _ => "Read puzzle clue"
        };

        public override string Use(PlayerInteraction user)
        {
            if (kind == Kind.MissingPage)
            {
                user.Inventory.Collect(HouseObjectives.PageId, "Loose diary page");
                gameObject.SetActive(false);
            }
            HouseAudio.World(this, HouseCue.Paper);
            house.Read(kind switch
            {
                Kind.StudyClue => house.StudyClue,
                Kind.BreakerClue => house.BreakerClue,
                Kind.MissingPage => house.PageClue,
                _ => message
            });
            return null;
        }
    }
}
