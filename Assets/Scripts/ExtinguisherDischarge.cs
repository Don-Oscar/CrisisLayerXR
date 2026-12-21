using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace CrisisLayerXR
{
    [RequireComponent(typeof(XRGrabInteractable))]
    public sealed class ExtinguisherDischarge : MonoBehaviour
    {
        [SerializeField, Min(.1f)] float capacitySeconds = 18;
        [SerializeField] Transform nozzle;
        [SerializeField] ParticleSystem spray;
        [SerializeField] Text chargeLabel;
        [SerializeField] Image chargeBar;
        [SerializeField, Min(.1f)] float suppressionRange = 3;
        [SerializeField, Min(0)] float suppressionPerSecond = .22f;
        readonly RaycastHit[] hitBuffer = new RaycastHit[32];
        XRGrabInteractable grab;
        bool triggerHeld;

        public float CapacitySeconds => capacitySeconds;
        public float RemainingSeconds { get; private set; }
        public bool IsDischarging { get; private set; }
        public ParticleSystem Spray => spray;
        public Transform Nozzle => nozzle;
        public float SuppressionRange => suppressionRange;
        public LocalizedFire CurrentTarget { get; private set; }

        void Awake()
        {
            grab = GetComponent<XRGrabInteractable>();
            RemainingSeconds = capacitySeconds;
            if (nozzle == null || spray == null || chargeLabel == null || chargeBar == null)
            {
                Debug.LogError("Extintor: faltan referencias de boquilla, partículas o indicador.", this);
                enabled = false;
                return;
            }
            StopSpray();
            RefreshDisplay();
        }

        void OnEnable()
        {
            if (grab == null) grab = GetComponent<XRGrabInteractable>();
            grab.activated.AddListener(OnActivated);
            grab.deactivated.AddListener(OnDeactivated);
            grab.selectExited.AddListener(OnReleased);
        }

        void OnDisable()
        {
            if (grab != null)
            {
                grab.activated.RemoveListener(OnActivated);
                grab.deactivated.RemoveListener(OnDeactivated);
                grab.selectExited.RemoveListener(OnReleased);
            }
            triggerHeld = false;
            StopSpray();
        }

        void OnActivated(ActivateEventArgs args) { triggerHeld = grab.isSelected; }
        void OnDeactivated(DeactivateEventArgs args) { triggerHeld = false; StopSpray(); }
        void OnReleased(SelectExitEventArgs args) { triggerHeld = false; StopSpray(); }

        void Update()
        {
            CurrentTarget = null;
            bool active = triggerHeld && grab.isSelected && RemainingSeconds > 0 && Time.deltaTime > 0;
            if (active)
            {
                float dischargeTime = Mathf.Min(RemainingSeconds, Time.deltaTime);
                RemainingSeconds = Mathf.Max(0, RemainingSeconds - dischargeTime);
                ApplySuppression(dischargeTime);
                active = RemainingSeconds > 0;
            }
            if (active && !IsDischarging)
            {
                spray.Play(true);
                IsDischarging = true;
            }
            else if (!active && IsDischarging) StopSpray();
            RefreshDisplay();
        }

        void ApplySuppression(float duration)
        {
            int count = Physics.RaycastNonAlloc(nozzle.position, nozzle.forward, hitBuffer,
                suppressionRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            // An overflowing buffer cannot reliably identify the closest obstruction.
            if (count == hitBuffer.Length) return;
            float nearest = float.PositiveInfinity;
            LocalizedFire target = null;
            for (int i = 0; i < count; i++)
            {
                var collider = hitBuffer[i].collider;
                if (collider.transform.IsChildOf(transform)) continue;
                var fire = collider.GetComponentInParent<LocalizedFire>();
                if (collider.isTrigger && fire == null) continue;
                if (hitBuffer[i].distance >= nearest) continue;
                nearest = hitBuffer[i].distance;
                target = fire;
            }
            CurrentTarget = target;
            if (target != null) target.ApplySuppression(suppressionPerSecond * duration);
        }

        void StopSpray()
        {
            IsDischarging = false;
            CurrentTarget = null;
            if (spray != null) spray.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        float displayedSeconds = -1f;
        float displayedCapacity = -1f;
        int displayedPercent = -1;
        string displayedTime;

        void RefreshDisplay()
        {
            if (RemainingSeconds == displayedSeconds && capacitySeconds == displayedCapacity) return;
            displayedSeconds = RemainingSeconds;
            displayedCapacity = capacitySeconds;
            float ratio = Mathf.Clamp01(RemainingSeconds / Mathf.Max(.1f, capacitySeconds));
            if (chargeBar != null) chargeBar.fillAmount = ratio;
            if (chargeLabel == null) return;
            if (RemainingSeconds <= 0f)
            {
                chargeLabel.text = "EXTINTOR VACIO";
                displayedPercent = -1;
                return;
            }

            // La barra sigue la carga exacta. Solo reconstruimos el texto si cambia lo visible.
            int percent = Mathf.CeilToInt(ratio * 100);
            string time = RemainingSeconds.ToString("0.0");
            if (percent == displayedPercent && time == displayedTime) return;
            displayedPercent = percent;
            displayedTime = time;
            chargeLabel.text = "EXTINTOR  " + percent + "%   ·   " + time + " s";
        }
    }
}
