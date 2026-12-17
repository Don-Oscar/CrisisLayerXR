using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace CrisisLayerXR
{
    [RequireComponent(typeof(ExtinguisherDischarge), typeof(XRGrabInteractable))]
    public sealed class ExtinguisherFeedback : MonoBehaviour
    {
        [SerializeField] AudioSource impactAudio;
        [SerializeField] AudioSource dischargeAudio;
        [SerializeField] AudioClip defaultImpact;
        [SerializeField] ParticleSystem impactParticles;
        [SerializeField] Text impactLabel;
        [SerializeField, Min(0f)] float minImpactSpeed = .35f;
        [SerializeField, Min(.01f)] float fullImpactSpeed = 3f;
        [SerializeField, Min(0f)] float impactCooldown = .14f;

        XRGrabInteractable grab;
        ExtinguisherDischarge discharge;
        HapticImpulsePlayer haptics;
        float nextImpact;
        float nextDischargePulse;
        float labelUntil;

        public int ImpactCount { get; private set; }
        public string LastSurface { get; private set; }
        public Collider LastImpactCollider { get; private set; }
        public float LastImpactSpeed { get; private set; }
        public float LastImpactVolume { get; private set; }
        public float LastImpactAmplitude { get; private set; }
        public float LastImpactDuration { get; private set; }
        public HapticImpulsePlayer HapticOutput => haptics;

        void Awake()
        {
            grab = GetComponent<XRGrabInteractable>();
            discharge = GetComponent<ExtinguisherDischarge>();
        }

        void OnEnable()
        {
            grab.selectEntered.AddListener(OnGrabbed);
            grab.selectExited.AddListener(OnReleased);
        }

        void OnDisable()
        {
            grab.selectEntered.RemoveListener(OnGrabbed);
            grab.selectExited.RemoveListener(OnReleased);
            haptics = null;
            if (dischargeAudio != null) dischargeAudio.Stop();
        }

        void OnGrabbed(SelectEnterEventArgs args)
        {
            haptics = args.interactorObject.transform.GetComponentInParent<HapticImpulsePlayer>();
            Pulse(.22f, .045f);
        }

        void OnReleased(SelectExitEventArgs args)
        {
            haptics = null;
            if (dischargeAudio != null) dischargeAudio.Stop();
        }

        void LateUpdate()
        {
            if (impactLabel != null && impactLabel.enabled && Time.time >= labelUntil)
                impactLabel.enabled = false;

            if (dischargeAudio == null) return;
            if (!discharge.IsDischarging)
            {
                if (dischargeAudio.isPlaying) dischargeAudio.Stop();
                nextDischargePulse = 0;
                return;
            }

            if (!dischargeAudio.isPlaying) dischargeAudio.Play();
            if (Time.time >= nextDischargePulse)
            {
                Pulse(.15f, .10f);
                nextDischargePulse = Time.time + .14f;
            }
        }

        void OnCollisionEnter(Collision collision)
        {
            if (!isActiveAndEnabled || Time.time < nextImpact || collision.contactCount == 0) return;
            var contact = collision.GetContact(0);
            // Remove the tangential component, so brushing along a desk is not a hard hit.
            float speed = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, contact.normal));
            if (speed < minImpactSpeed) return;
            nextImpact = Time.time + impactCooldown;

            LastImpactCollider = contact.otherCollider;
            LastImpactCollider.TryGetComponent<ImpactSurface>(out var surface);
            float strength = Mathf.InverseLerp(minImpactSpeed,
                Mathf.Max(minImpactSpeed + .01f, fullImpactSpeed), speed);
            LastSurface = surface != null ? surface.SurfaceName : "Superficie";
            LastImpactSpeed = speed;
            LastImpactVolume = Mathf.Lerp(.08f, .88f, strength);
            LastImpactAmplitude = Mathf.Lerp(.12f, 1f, strength) * (surface != null ? surface.HapticAmplitude : .32f);
            LastImpactDuration = surface != null ? surface.HapticDuration : .055f;
            ImpactCount++;

            var clip = surface != null && surface.ImpactClip != null ? surface.ImpactClip : defaultImpact;
            if (clip != null && impactAudio != null) impactAudio.PlayOneShot(clip, LastImpactVolume);

            if (grab.isSelected)
            {
                Pulse(LastImpactAmplitude, LastImpactDuration);
                nextDischargePulse = Time.time + Mathf.Max(.20f, LastImpactDuration);
            }

            if (impactLabel != null)
            {
                impactLabel.text = LastSurface + "  ·  " + Mathf.RoundToInt(strength * 100) + "% de impacto";
                impactLabel.enabled = true;
                labelUntil = Time.time + 1.8f;
            }

            if (impactParticles == null) return;
            var emit = new ParticleSystem.EmitParams
            {
                position = contact.point + contact.normal * .025f,
                velocity = contact.normal * Mathf.Lerp(.4f, 1.3f, strength),
                startColor = surface != null ? surface.ImpactColor : Color.white,
                startSize = Mathf.Lerp(.11f, .25f, strength)
            };
            impactParticles.Emit(emit, 1);
        }

        void Pulse(float amplitude, float duration)
        {
            if (haptics != null) haptics.SendHapticImpulse(amplitude, duration);
        }
    }
}
