using UnityEngine;
using UnityEngine.Rendering;

namespace BeyondTheSilence.Player
{
    // A renderer-only pose. The original leaf, props, colliders and navigation never move.
    internal sealed class HorrorVisual
    {
        private readonly Transform source;
        private readonly Transform proxy;
        private readonly MeshRenderer[] originals;
        private readonly bool[] wasRendering;
        public bool Available => proxy && proxy.childCount > 0;

        public HorrorVisual(Transform source, Transform owner)
        {
            this.source = source;
            originals = source.GetComponentsInChildren<MeshRenderer>();
            wasRendering = new bool[originals.Length];
            proxy = new GameObject(source.name + " scare visual").transform;
            proxy.SetParent(owner, false);
            proxy.gameObject.SetActive(false);

            foreach (var original in originals)
            {
                var filter = original.GetComponent<MeshFilter>();
                if (!filter || !filter.sharedMesh) continue;
                var pose = new GameObject(original.name).transform;
                pose.SetParent(proxy, false);
                pose.localPosition = source.InverseTransformPoint(original.transform.position);
                pose.localRotation = Quaternion.Inverse(source.rotation) * original.transform.rotation;
                var scale = original.transform.lossyScale;
                var sourceScale = source.lossyScale;
                pose.localScale = new Vector3(scale.x / sourceScale.x, scale.y / sourceScale.y, scale.z / sourceScale.z);
                pose.gameObject.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
                var renderer = pose.gameObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterials = original.sharedMaterials;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = original.receiveShadows;
            }
        }

        public void Begin()
        {
            for (int i = 0; i < originals.Length; i++)
            {
                wasRendering[i] = originals[i].forceRenderingOff;
                originals[i].forceRenderingOff = true;
            }
            Pose(0, Vector3.zero);
            proxy.gameObject.SetActive(true);
        }

        public void Pose(float angle, Vector3 offset)
        {
            proxy.SetPositionAndRotation(source.position + offset, source.rotation * Quaternion.Euler(0, angle, 0));
            proxy.localScale = source.lossyScale;
        }

        public void Restore()
        {
            if (proxy) proxy.gameObject.SetActive(false);
            for (int i = 0; i < originals.Length; i++)
                if (originals[i]) originals[i].forceRenderingOff = wasRendering[i];
        }
    }
}
