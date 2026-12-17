using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace CrisisLayerXR
{
    // Converts movement of the selected XRI attach point into torque about a joint's axis.
    [RequireComponent(typeof(Rigidbody))]
    public sealed class JointHandle : XRBaseInteractable
    {
        [SerializeField] Transform handle;
        [SerializeField] Vector3 axis = Vector3.up;
        [SerializeField] float maxAngle = 90f;
        [SerializeField] float stiffness = 12f;
        [SerializeField] float damping = 2.5f;
        [SerializeField] float maxTorque = 10f;
        [SerializeField] float pullDistanceScale = 1.45f;

        Rigidbody body;
        Vector3 worldAxis, restArm, initialHand, initialArm;
        Transform hand;

        public float Angle => Vector3.SignedAngle(restArm, Vector3.ProjectOnPlane(handle.position - body.position, worldAxis), worldAxis);

        protected override void Awake()
        {
            body = GetComponent<Rigidbody>();
            worldAxis = transform.TransformDirection(axis).normalized;
            restArm = Vector3.ProjectOnPlane(handle.position - body.position, worldAxis);
            base.Awake();
        }

        public override Transform GetAttachTransform(IXRInteractor interactor) => handle;

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            hand = args.interactorObject.GetAttachTransform(this);
            initialHand = hand.position;
            initialArm = handle.position - body.position;
        }

        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            hand = null;
            base.OnSelectExited(args);
        }

        protected override void OnDisable()
        {
            hand = null;
            base.OnDisable();
        }

        void FixedUpdate()
        {
            if (hand == null) return;
            var requestedArm = Vector3.ProjectOnPlane(initialArm + (hand.position - initialHand) * pullDistanceScale, worldAxis);
            if (requestedArm.sqrMagnitude < .0001f) return;
            float targetAngle = Mathf.Clamp(Vector3.SignedAngle(restArm, requestedArm, worldAxis), 0f, maxAngle);
            float velocity = Vector3.Dot(body.angularVelocity, worldAxis);
            float torque = (targetAngle - Angle) * Mathf.Deg2Rad * stiffness - velocity * damping;
            body.AddTorque(worldAxis * Mathf.Clamp(torque, -maxTorque, maxTorque));
        }
    }
}
