using UnityEngine;

namespace CrisisLayerXR
{
    public sealed class LocalizedFire : MonoBehaviour
    {
        [SerializeField] ParticleSystem flames;
        [SerializeField] Light glow;

        [Header("Evolución del foco")]
        [SerializeField] PracticeMission mission;
        [SerializeField, Min(0f)] float smokeOnlySeconds = 3f;
        [SerializeField, Min(.1f)] float growthSeconds = 7f;
        [SerializeField, Range(.05f, 1f)] float initialStrength = .25f;

        [Header("Propagación")]
        [SerializeField] LocalizedFire source;
        [SerializeField, Min(1f)] float spreadAfterSeconds = 14f;
        [SerializeField] ParticleSystem embers;
        [SerializeField] GameObject scorch;
        [SerializeField] SphereCollider target;

        [Tooltip("Si se asigna, este foco es opcional. Solo recibe calor mientras arda al menos una de las dos fuentes.")]
        [SerializeField] LocalizedFire otherHeatSource;
        [SerializeField] ParticleSystem[] edgeFlames = System.Array.Empty<ParticleSystem>();
        [SerializeField, Range(0f, 1f)] float edgeThreshold = .58f;
        float heatSeconds;

        public bool HasStarted { get; private set; }
        public bool Spreading => source && !HasStarted && transferred;
        bool transferred;
        float fullEmission, fullSize, fullLight, fullSpeed, elapsed;
        bool cooling;
        public float Strength { get; private set; }
        public float FlameLevel { get; private set; }
        public bool IsExtinguished => HasStarted && Strength <= 0f;
        public ParticleSystem Flames => flames;
        public Light Glow => glow;

        void Awake()
        {
            if (!flames || !glow)
            {
                Debug.LogError("Foco: faltan referencias de partículas o luz.", this);
                enabled = false;
                return;
            }
            HasStarted = !source;
            Strength = !HasStarted ? 0f : mission ? initialStrength : 1f;
            if (target) target.enabled = HasStarted;
            if (scorch) scorch.SetActive(false);
            if (embers) embers.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            fullEmission = flames.emission.rateOverTimeMultiplier;
            fullSize = flames.main.startSizeMultiplier;
            fullSpeed = flames.main.startSpeedMultiplier;
            fullLight = glow.intensity;
            if (mission) mission.Finished += Finish;
            StopFlames();
            if (HasStarted) RefreshVisuals();
        }

        void OnDestroy()
        {
            if (mission) mission.Finished -= Finish;
        }

        void Finish(PracticeMission _)
        {
            StopFlames();
            if (embers) embers.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        void StopFlames()
        {
            FlameLevel = 0f;
            glow.enabled = false;
            foreach (var edge in edgeFlames)
                if (edge) edge.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            flames.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        void Update()
        {
            if (!mission || !mission.IsInteractionAllowed || mission.IsFinished ||
                IsExtinguished || Time.deltaTime <= 0f) return;

            if (!HasStarted)
            {
                if (otherHeatSource)
                {
                    if (!source.HasStarted) return;
                    float heat = Mathf.Max(source.FlameLevel, otherHeatSource.FlameLevel);
                    if (heat <= 0f) return;
                    heatSeconds += heat * Time.deltaTime;
                    if (heatSeconds < spreadAfterSeconds) return;
                    if (embers) embers.Play();
                }
                else
                {
                    if (!transferred)
                    {
                        if (source.elapsed < spreadAfterSeconds && !source.cooling) return;
                        transferred = true;
                        if (embers) embers.Play();
                    }
                    elapsed += Time.deltaTime;
                    if (embers && elapsed < embers.main.startLifetime.constant) return;
                    elapsed = 0f;
                }
                HasStarted = true;
                if (target) target.enabled = true;
                Strength = initialStrength;
            }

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
            if (!isActiveAndEnabled || !HasStarted || IsExtinguished || !(amount > 0f) || float.IsInfinity(amount)) return;
            if (mission && (!mission.IsInteractionAllowed || mission.IsFinished)) return;
            // A hit stops growth. A miss consumes agent but never reaches this method.
            cooling = true;
            Strength = Mathf.Max(0, Strength - amount);
            if (IsExtinguished && target) target.enabled = false;
            RefreshVisuals();
        }

        void RefreshVisuals()
        {
            float ignition = mission ? Mathf.Clamp01((elapsed - smokeOnlySeconds) / .6f) : 1f;
            float previous = FlameLevel;
            FlameLevel = Strength * ignition;
            if (FlameLevel > 0f)
            {
                foreach (var edge in edgeFlames)
                {
                    if (!edge) continue;
                    if (FlameLevel >= edgeThreshold && !edge.isPlaying) edge.Play(false);
                    if (FlameLevel < edgeThreshold && edge.isEmitting)
                        edge.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                }
                if (scorch && !scorch.activeSelf) scorch.SetActive(true);
                // El sistema de partículas conserva su configuración entre fotogramas.
                // La luz continúa parpadeando aunque la intensidad del foco se estabilice.
                if (FlameLevel != previous)
                {
                    var emission = flames.emission;
                    emission.rateOverTimeMultiplier = fullEmission * Mathf.Sqrt(FlameLevel);
                    var main = flames.main;
                    main.startSizeMultiplier = fullSize * Mathf.Lerp(.32f, 1f, FlameLevel);
                    main.startSpeedMultiplier = fullSpeed * Mathf.Lerp(.46f, 1f, FlameLevel);
                }
                if (!flames.isPlaying) flames.Play(false);
                glow.enabled = true;
                float flicker = .88f + .24f * Mathf.PerlinNoise(elapsed * 7f, .34f);
                glow.intensity = fullLight * FlameLevel * flicker;
            }
            else if (IsExtinguished) StopFlames();
        }
    }
}
