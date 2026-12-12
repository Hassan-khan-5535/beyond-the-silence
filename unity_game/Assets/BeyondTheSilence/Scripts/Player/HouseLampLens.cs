using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class HouseLampLens : MonoBehaviour
    {
        [SerializeField] private HouseObjectives objectives;
        [SerializeField] private MeshRenderer lens;
        [SerializeField] private Material unlit;
        [SerializeField] private Material lit;

        private void OnEnable()
        {
            objectives.BreakerOperated += Refresh;
            SetLit(objectives.PowerRestored);
        }

        private void OnDisable() => objectives.BreakerOperated -= Refresh;

        private void Refresh(int breaker, bool correct) => SetLit(objectives.PowerRestored);

        internal Material Material { get => lens.sharedMaterial; set => lens.sharedMaterial = value; }
        internal Material LitMaterial => lit;
        public void SetLit(bool powered) => lens.sharedMaterial = powered ? lit : unlit;
    }
}
