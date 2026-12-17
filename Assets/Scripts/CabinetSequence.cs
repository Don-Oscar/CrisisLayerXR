using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace CrisisLayerXR
{
    public sealed class CabinetSequence : MonoBehaviour, IXRSelectFilter
    {
        [SerializeField] JointHandle door;
        [SerializeField] JointHandle lever;
        [SerializeField] XRGrabInteractable extinguisher;
        [SerializeField] Light statusLight;
        [SerializeField] Renderer signal;
        [SerializeField] Material readyMaterial;
        [SerializeField] Text instructions;
        [SerializeField] float openAngle = 52f;
        [SerializeField] float activationAngle = 30f;
        int displayedState = -1;

        public bool IsReady { get; private set; }
        public bool HasOpened { get; private set; }
        public bool canProcess => isActiveAndEnabled;
        public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => IsReady;

        void OnEnable() => extinguisher.selectFilters.Add(this);
        void OnDisable() => extinguisher.selectFilters.Remove(this);

        void Update()
        {
            // Opening the physical door exposes the tool. A held lever must cross its threshold.
            bool open = door.Angle >= openAngle;
            if (open) HasOpened = true;
            if (!IsReady && open && lever.isSelected && lever.Angle >= activationAngle)
            {
                IsReady = true;
                signal.sharedMaterial = readyMaterial;
                statusLight.enabled = true;
            }

            int state = IsReady ? 2 : open ? 1 : 0;
            if (state == displayedState) return;
            displayedState = state;
            instructions.text = state == 2 ? "LISTO · TOMA EL EXTINTOR"
                : state == 1 ? "2 · TIRA DE LA PALANCA"
                : "1 · ABRE EL GABINETE";
            instructions.color = IsReady ? new Color(.48f, 1f, .77f) : new Color(1f, .93f, .79f);
        }
    }
}
