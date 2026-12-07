using System;
using UnityEngine;

namespace BeyondTheSilence.Player
{
    public sealed class HouseFuseCover : MonoBehaviour
    {
        [SerializeField] private Transform cover;
        [SerializeField] private Transform fuse;
        [SerializeField] private Collider emptySlot;
        private bool inserted;
        private Vector3 seated;
        public bool Open { get; private set; }
        public bool SlotExposed => Open && Quaternion.Angle(cover.localRotation, Quaternion.identity) >= 65;
        public event Action CoverOpened;
        public event Action FuseInserted;

        public bool IsSlot(Collider surface) => surface == emptySlot;

        private void Awake()
        {
            seated = fuse.localPosition;
            enabled = false;
        }

        public void OpenCover()
        {
            if (Open) return;
            Open = true;
            enabled = true;
            CoverOpened?.Invoke();
            HouseAudio.World(this, HouseCue.FuseCover, cover.position);
        }

        public void InsertFuse()
        {
            if (inserted) return;
            inserted = true;
            fuse.localPosition = seated - Vector3.right * .16f;
            fuse.gameObject.SetActive(true);
            enabled = true;
            FuseInserted?.Invoke();
            HouseAudio.World(this, HouseCue.FuseInsert, fuse.position);
        }

        private void Update()
        {
            var rotation = Quaternion.Euler(0, 108, 0);
            cover.localRotation = Quaternion.RotateTowards(cover.localRotation, rotation, 360 * Time.deltaTime);
            if (inserted)
                fuse.localPosition = Vector3.MoveTowards(fuse.localPosition, seated, Time.deltaTime * .65f);
            if (Quaternion.Angle(cover.localRotation, rotation) < .01f && (!inserted || fuse.localPosition == seated))
                enabled = false;
        }
    }
}
