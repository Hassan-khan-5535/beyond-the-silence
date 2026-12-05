using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class HouseDrawer : InteractionTarget
    {
        [SerializeField] private string stableId;
        [SerializeField] private Transform drawer;
        [SerializeField] private Vector3 travel = new Vector3(0, 0, .24f);
        private Vector3 closed;
        private bool open;

        private void Awake() => closed = drawer.localPosition;

        public override string Hint(PlayerInteraction user) => open ? "Close drawer" : "Open drawer";

        public override string Use(PlayerInteraction user)
        {
            open = !open;
            return null;
        }

        private void Update()
        {
            var target = open ? closed + travel : closed;
            drawer.localPosition = Vector3.MoveTowards(drawer.localPosition, target, .85f * Time.deltaTime);
        }
    }
}
