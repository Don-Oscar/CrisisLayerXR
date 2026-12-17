using UnityEngine;
using UnityEngine.UI;

namespace CrisisLayerXR
{
    // The demonstration has one contained source. No propagation or reignition.
    public sealed class LocalizedFire : MonoBehaviour
    {
        [SerializeField] ParticleSystem flames;
        [SerializeField] Light glow;
        [SerializeField] Text statusLabel;

        [Header("Secuencia de la papelera")]
        [SerializeField] PracticeMission mission;
        [SerializeField, Min(0f)] float smokeOnlySeconds = 3f;
        [SerializeField, Min(.1f)] float growthSeconds = 7f;
        [SerializeField, Range(.05f, 1f)] float initialStrength = .25f;

        float fullEmission, fullSize, fullLight, fullSpeed, elapsed;
        bool cooling;
        int lastPercent = -1;
        public float Strength { get; private set; }
        public float FlameLevel { get; private set; }
        public bool IsExtinguished => Strength <= 0f;
        public ParticleSystem Flames => flames;
        public Light Glow => glow;
        public Text StatusLabel => statusLabel;

        void Awake()
        {
            if (!flames || !glow || !statusLabel)
            {
                Debug.LogError("Foco: faltan referencias de partículas, luz o estado.", this);
                enabled = false;
                return;
            }
            // Old scenes without a mission binding retain their instant full flame.
            Strength = mission ? initialStrength : 1f;
            fullEmission = flames.emission.rateOverTimeMultiplier;
            fullSize = flames.main.startSizeMultiplier;
            fullSpeed = flames.main.startSpeedMultiplier;
            fullLight = glow.intensity;
            if (mission) mission.Finished += Finish;
            StopFlames();
            RefreshVisuals();
        }

        void OnDestroy()
        {
            if (mission) mission.Finished -= Finish;
        }

        void Finish(PracticeMission _) => StopFlames();

        void StopFlames()
        {
            FlameLevel = 0f;
            glow.enabled = false;
            flames.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        void Update()
        {
            if (!mission || !mission.IsInteractionAllowed || mission.IsFinished ||
                IsExtinguished || Time.deltaTime <= 0f) return;

            elapsed += Time.deltaTime;
            if (!cooling)
            {
                float growth = Mathf.Clamp01((elapsed - smokeOnlySeconds) / Mathf.Max(.1f, growthSeconds));
                Strength = Mathf.SmoothStep(initialStrength, 1f, growth);
            }
            RefreshVisuals();
        }

        public void ApplySuppression(float amount)
        {
            if (!isActiveAndEnabled || IsExtinguished || !(amount > 0f) || float.IsInfinity(amount)) return;
            if (mission && (!mission.IsInteractionAllowed || mission.IsFinished)) return;
            // A hit stops growth. A miss consumes agent but never reaches this method.
            cooling = true;
            Strength = Mathf.Max(0, Strength - amount);
            RefreshVisuals();
        }

        void RefreshVisuals()
        {
            float ignition = mission ? Mathf.Clamp01((elapsed - smokeOnlySeconds) / .6f) : 1f;
            FlameLevel = Strength * ignition;
            if (FlameLevel > 0f)
            {
                var emission = flames.emission;
                emission.rateOverTimeMultiplier = fullEmission * Mathf.Sqrt(FlameLevel);
                var main = flames.main;
                main.startSizeMultiplier = fullSize * Mathf.Lerp(.32f, 1f, FlameLevel);
                main.startSpeedMultiplier = fullSpeed * Mathf.Lerp(.46f, 1f, FlameLevel);
                if (!flames.isPlaying) flames.Play(false);
                glow.enabled = true;
                float flicker = .88f + .24f * Mathf.PerlinNoise(elapsed * 7f, .34f);
                glow.intensity = fullLight * FlameLevel * flicker;
            }
            else if (IsExtinguished) StopFlames();

            int percent = IsExtinguished ? 0 : FlameLevel > 0f ? Mathf.CeilToInt(FlameLevel * 100f) : -2;
            if (percent == lastPercent) return;
            lastPercent = percent;
            statusLabel.text = IsExtinguished ? "FOCO CONTROLADO\nDetén la descarga"
                : percent < 0 ? "HUMO EN LA PAPELERA"
                : "PAPEL · LLAMA " + percent + "%\nApunta y descarga a menos de 3 m";
            statusLabel.color = IsExtinguished ? new Color(.25f, 1, .75f) : new Color(1, .8f, .4f);
        }
    }
}
