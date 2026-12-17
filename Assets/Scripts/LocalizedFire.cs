using UnityEngine;
using UnityEngine.UI;

namespace CrisisLayerXR
{
    // A single abstract practice target: no spread, reignition or real fire physics.
    public sealed class LocalizedFire : MonoBehaviour
    {
        [SerializeField] ParticleSystem flames;
        [SerializeField] Light glow;
        [SerializeField] Text statusLabel;
        float fullEmission, fullSize, fullLight;

        public float Strength { get; private set; } = 1;
        public bool IsExtinguished => Strength <= 0;
        public ParticleSystem Flames => flames;
        public Light Glow => glow;
        public Text StatusLabel => statusLabel;

        void Awake()
        {
            if (flames == null || glow == null || statusLabel == null)
            {
                Debug.LogError("Foco: faltan referencias de partículas, luz o estado.", this);
                enabled = false;
                return;
            }
            Strength = 1;
            fullEmission = flames.emission.rateOverTimeMultiplier;
            fullSize = flames.main.startSizeMultiplier;
            fullLight = glow.intensity;
            RefreshVisuals();
            flames.Play(true);
        }

        public void ApplySuppression(float amount)
        {
            if (!isActiveAndEnabled || IsExtinguished || amount <= 0 || float.IsNaN(amount) || float.IsInfinity(amount)) return;
            Strength = Mathf.Max(0, Strength - amount);
            RefreshVisuals();
        }

        void RefreshVisuals()
        {
            var emission = flames.emission;
            emission.rateOverTimeMultiplier = fullEmission * Strength;
            var main = flames.main;
            main.startSizeMultiplier = fullSize * Mathf.Lerp(.35f, 1, Strength);
            glow.intensity = fullLight * Strength;
            glow.enabled = !IsExtinguished;
            statusLabel.text = IsExtinguished
                ? "FOCO CONTROLADO\nDetén la descarga"
                : "FOCO DE PRÁCTICA  " + Mathf.CeilToInt(Strength * 100) + "%\nApunta y descarga a menos de 3 m";
            statusLabel.color = IsExtinguished ? new Color(.25f, 1, .75f) : new Color(1, .8f, .4f);
            if (IsExtinguished)
                flames.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
