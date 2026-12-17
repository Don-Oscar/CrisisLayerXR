using UnityEngine;

namespace CrisisLayerXR
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider))]
    public sealed class ImpactSurface : MonoBehaviour
    {
        [SerializeField] string surfaceName = "Superficie";
        [SerializeField] AudioClip impactClip;
        [SerializeField] Color impactColor = Color.white;
        [SerializeField, Range(0f, 1f)] float hapticAmplitude = .5f;
        [SerializeField, Min(.01f)] float hapticDuration = .07f;

        public string SurfaceName => surfaceName;
        public AudioClip ImpactClip => impactClip;
        public Color ImpactColor => impactColor;
        public float HapticAmplitude => hapticAmplitude;
        public float HapticDuration => hapticDuration;
    }
}
