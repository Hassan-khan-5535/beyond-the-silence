using System;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class HouseDrawer : InteractionTarget
    {
        [SerializeField] private string stableId;
        [SerializeField] private Transform drawer;
        [SerializeField] private Vector3 travel = new Vector3(0, 0, .24f);
        [SerializeField] private HouseObjectives combinationLock;
        [SerializeField] private GameObject contents;
        [SerializeField] private GameObject clue;
        private Vector3 closed;
        private bool open;
        public event Action<bool> StateChanged;

        private void Awake()
        {
            closed = drawer.localPosition;
            UpdateContents(false);
        }

        private void UpdateContents(bool visible)
        {
            if (contents != null && (!visible || !contents.GetComponent<QuestPickup>().Collected))
                contents.SetActive(visible);
            if (clue != null) clue.SetActive(visible);
        }

        public override string Hint(PlayerInteraction user) => combinationLock != null && !combinationLock.DrawerUnlocked
            ? "Inspect study combination lock" : open ? "Close drawer" : "Open drawer";

        public override string Use(PlayerInteraction user)
        {
            if (combinationLock != null && !combinationLock.DrawerUnlocked)
                combinationLock.OpenCombination(this);
            else
                SetOpen(!open);
            return null;
        }

        internal void SetOpen(bool value)
        {
            open = value;
            UpdateContents(open);
            StateChanged?.Invoke(open);
            HouseAudio.World(this, open ? HouseCue.DrawerOpen : HouseCue.DrawerClose, drawer.position);
        }

        private void Update()
        {
            var target = open ? closed + travel : closed;
            drawer.localPosition = Vector3.MoveTowards(drawer.localPosition, target, .85f * Time.deltaTime);
        }
    }
}
