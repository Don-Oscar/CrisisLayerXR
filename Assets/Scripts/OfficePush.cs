using UnityEngine;

namespace CrisisLayerXR
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class OfficePush : MonoBehaviour
    {
        // CharacterController movement does not apply physics forces by itself.
        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            var body = hit.rigidbody;
            if (!body || body.isKinematic || !body.TryGetComponent<OfficeProp>(out _) ||
                hit.moveDirection.y < -.4f || Time.deltaTime <= 0f) return;
            var heading = Vector3.ProjectOnPlane(hit.moveDirection, Vector3.up);
            float speed = Mathf.Clamp(hit.moveLength / Time.deltaTime, 0f, 1.5f);
            float delta = speed - Vector3.Dot(body.linearVelocity, heading);
            if (delta > 0f)
                body.AddForceAtPosition(heading * Mathf.Min(14f, delta * body.mass * 3f), hit.point, ForceMode.Force);
        }
    }
}
