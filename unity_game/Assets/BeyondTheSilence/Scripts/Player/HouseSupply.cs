using System;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class HouseSupply : InteractionTarget
    {
        public enum Kind { Battery, FirstAid }

        [SerializeField] private string stableId;
        [SerializeField] private Kind kind;
        [SerializeField] private Transform[] sites;
        [SerializeField, Min(1f)] private float healAmount = 35f;
        private bool collected;
        public string Id => stableId;
        public Kind Type => kind;
        public float HealAmount => healAmount;
        public event Action<Kind> Collected;

        private string Label => kind == Kind.Battery ? "Spare battery" : "First-aid kit";

        internal void Place(System.Random random)
        {
            if (sites.Length != 0) SeatOn(sites[random.Next(sites.Length)].position);
        }

        public override string Hint(PlayerInteraction user) => "Take " + Label.ToLowerInvariant();

        public override string Use(PlayerInteraction user)
        {
            if (collected || !user.Inventory.Collect(stableId, Label)) return null;
            collected = true;
            gameObject.SetActive(false);
            Collected?.Invoke(kind);
            HouseAudio.World(this, kind == Kind.Battery ? HouseCue.Battery : HouseCue.FirstAid);
            return null;
        }
    }
}
