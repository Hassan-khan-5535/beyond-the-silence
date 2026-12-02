using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class HouseAnchor : MonoBehaviour
    {
        [SerializeField] private string stableId;
        public string StableId => stableId;
    }
}
