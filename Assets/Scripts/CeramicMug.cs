using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace CrisisLayerXR
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody), typeof(XRGrabInteractable), typeof(AudioSource))]
    public sealed class CeramicMug : MonoBehaviour
    {
        [Header("Cerámica")]
        [SerializeField] GameObject intact;
        [SerializeField] Transform fragments;
        [SerializeField] AudioClip tap;
        [SerializeField] AudioClip crack;
        [SerializeField] MugSignal indicator;
        [SerializeField] CharacterController player;
        [Header("Velocidad normal al contacto (m/s)")]
        [SerializeField, Min(.05f)] float minimumSpeed = .32f;
        [SerializeField, Min(.5f)] float shatterSpeed = 3.1f;
        [SerializeField, Min(.5f)] float loudestSpeed = 4.8f;
        [SerializeField, Min(0f)] float releaseFeedbackSeconds = .8f;

        XRGrabInteractable grab;
        Rigidbody body;
        AudioSource speaker;
        HapticImpulsePlayer hand;
        float releaseUntil, nextTap;
        Vector3 push;
        bool splitPending;

        public bool Broken { get; private set; }
        public float LastSpeed { get; private set; }
        public float LastVolume { get; private set; }
        public float LastPulse { get; private set; }
        public int ImpactCount { get; private set; }

        void Awake()
        {
            grab = GetComponent<XRGrabInteractable>();
            body = GetComponent<Rigidbody>();
            speaker = GetComponent<AudioSource>();
        }

        void OnEnable()
        {
            grab.selectEntered.AddListener(OnGrab);
            grab.selectExited.AddListener(OnRelease);
        }

        void OnDisable()
        {
            grab.selectEntered.RemoveListener(OnGrab);
            grab.selectExited.RemoveListener(OnRelease);
            hand = null;
        }

        void OnGrab(SelectEnterEventArgs args)
        {
            hand = args.interactorObject.transform.GetComponentInParent<HapticImpulsePlayer>();
            if (hand) hand.SendHapticImpulse(.16f, .035f);
            indicator.Show("Taza de cerámica  ·  agarrada", .9f);
        }

        void OnRelease(SelectExitEventArgs args)
        {
            // A short grace period covers a fall from the desk to the floor.
            releaseUntil = Time.time + releaseFeedbackSeconds;
            if (args.isCanceled || Broken) hand = null;
        }

        void OnCollisionEnter(Collision collision)
        {
            if (Broken || !isActiveAndEnabled || Time.timeScale <= 0f) return;
            float speed = 0;
            Vector3 normal = Vector3.up;
            for (int i = 0; i < collision.contactCount; i++)
            {
                var contact = collision.GetContact(i);
                float projected = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, contact.normal));
                if (projected <= speed) continue;
                normal = contact.normal;
                speed = projected;
            }

            bool shatter = speed >= shatterSpeed;
            // Rebounds cannot mask a subsequent hard impact.
            if (!shatter && (speed < minimumSpeed || Time.time < nextTap)) return;
            nextTap = Time.time + .12f;
            LastSpeed = speed;
            ImpactCount++;
            float strength = Mathf.InverseLerp(minimumSpeed, Mathf.Max(shatterSpeed, loudestSpeed), speed);
            LastVolume = Mathf.Lerp(.09f, .96f, strength);
            speaker.clip = shatter ? crack : tap;
            speaker.volume = LastVolume;
            speaker.Play();

            LastPulse = 0f;
            if (grab.isSelected || (releaseUntil > 0 && Time.time <= releaseUntil))
            {
                LastPulse = Mathf.Lerp(.085f, .87f, strength);
                if (hand) hand.SendHapticImpulse(LastPulse, shatter ? .125f : Mathf.Lerp(.025f, .078f, strength));
            }
            string state = shatter ? "Taza rota" : "Cerámica";
            string pulse = LastPulse > 0 ? $"  ·  Pulso {Mathf.RoundToInt(100f * LastPulse)}%" : "";
            indicator.Show($"{state}  ·  Volumen {Mathf.RoundToInt(100f * LastVolume)}%{pulse}", shatter ? 2.1f : 1.25f);
            if (!shatter) return;
            Broken = splitPending = true;
            push = normal;
        }

        void LateUpdate()
        {
            if (!grab.isSelected && Time.time > releaseUntil) hand = null;
            if (!splitPending) return;
            splitPending = false;
            // Resolve the XR release outside the physics callback. Leave the speaker at the impact.
            grab.throwOnDetach = false;
            // XRI does not clear its manual selection flag when an object is disabled.
            if (grab.firstInteractorSelecting is XRBaseInteractor owner && owner.isPerformingManualInteraction)
                owner.EndManualInteraction();
            grab.enabled = false;
            body.isKinematic = true;
            body.detectCollisions = false;
            foreach (var hitbox in grab.colliders) hitbox.enabled = false;
            intact.SetActive(false);
            fragments.SetParent(null, true);
            fragments.gameObject.SetActive(true);
            int i = 0;
            foreach (Transform piece in fragments)
            {
                var shard = piece.GetComponent<Rigidbody>();
                if (player) Physics.IgnoreCollision(piece.GetComponent<Collider>(), player);
                Vector3 outward = Vector3.ProjectOnPlane(piece.position - transform.position, push).normalized;
                shard.linearVelocity = outward * (.38f + .08f * (i % 4)) + push * (.28f + .11f * (i % 3));
                shard.angularVelocity = new Vector3(i % 2 == 0 ? -5f : 6f, i - 4f, 4f);
                i++;
            }
        }
    }
}
