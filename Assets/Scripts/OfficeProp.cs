using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

namespace CrisisLayerXR
{
    [DisallowMultipleComponent, RequireComponent(typeof(Rigidbody), typeof(XRGrabInteractable))]
    public sealed class OfficeProp : MonoBehaviour
    {
        [SerializeField] AudioSource sound;
        [SerializeField] CharacterController ignorePlayer;
        float nextHit;
        XRGrabInteractable grab;

        void Start()
        {
            grab = GetComponent<XRGrabInteractable>();
            if (ignorePlayer)
                foreach (var shape in grab.colliders)
                    Physics.IgnoreCollision(shape, ignorePlayer);
        }

        void OnCollisionEnter(Collision collision)
        {
            if (!grab || Time.time < nextHit || Time.timeScale <= 0f || collision.contactCount == 0) return;
            float speed = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, collision.GetContact(0).normal));
            if (speed < .58f) return;
            nextHit = Time.time + .19f;
            float strength = Mathf.InverseLerp(.58f, 4.6f, speed);
            if (sound) sound.PlayOneShot(sound.clip, Mathf.Lerp(.09f, .65f, strength));
            if (grab.firstInteractorSelecting != null)
            {
                var output = grab.firstInteractorSelecting.transform.GetComponentInParent<HapticImpulsePlayer>();
                if (output) output.SendHapticImpulse(Mathf.Lerp(.07f, .48f, strength), .05f);
            }
        }
    }
}
