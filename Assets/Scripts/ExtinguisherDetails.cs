using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace CrisisLayerXR
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ExtinguisherDischarge), typeof(XRGrabInteractable))]
    public sealed class ExtinguisherDetails : MonoBehaviour
    {
        [SerializeField] Transform needle;
        [SerializeField] Transform triggerHandle;
        [SerializeField] GameObject safetyPin;
        [SerializeField, Range(0f, 30f)] float squeezeDegrees = 12f;
        [SerializeField] float emptyAngle = -112f;
        [SerializeField] float fullAngle = 112f;

        ExtinguisherDischarge discharge;
        XRGrabInteractable grab;
        Quaternion restingHandle;
        float squeeze;

        void Awake()
        {
            discharge = GetComponent<ExtinguisherDischarge>();
            grab = GetComponent<XRGrabInteractable>();
            restingHandle = triggerHandle.localRotation;
        }

        void OnEnable() => grab.selectEntered.AddListener(RemovePin);
        void OnDisable() => grab.selectEntered.RemoveListener(RemovePin);

        // A single grab removes the visual pin for this practice, even if the tool is put down.
        void RemovePin(SelectEnterEventArgs _) => safetyPin.SetActive(false);

        void LateUpdate()
        {
            float charge = Mathf.Clamp01(discharge.RemainingSeconds / discharge.CapacitySeconds);
            needle.localRotation = Quaternion.AngleAxis(Mathf.Lerp(emptyAngle, fullAngle, charge), Vector3.forward);
            squeeze = Mathf.MoveTowards(squeeze, discharge.IsDischarging ? 1f : 0f, Time.deltaTime * 8f);
            triggerHandle.localRotation = restingHandle * Quaternion.AngleAxis(squeeze * squeezeDegrees, Vector3.forward);
        }
    }
}
