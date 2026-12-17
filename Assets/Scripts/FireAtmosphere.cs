using UnityEngine;

namespace CrisisLayerXR
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LocalizedFire))]
    public sealed class FireAtmosphere : MonoBehaviour
    {
        [SerializeField] PracticeMission mission;
        [SerializeField] Transform viewer;
        [SerializeField] BoxCollider room;
        [SerializeField] ParticleSystem smoke;
        [SerializeField] AudioSource fireAudio;
        [SerializeField, Min(1f)] float fillSeconds = 40f;
        [SerializeField, Min(1f)] float clearSeconds = 11f;
        [SerializeField, Range(0f, .06f)] float maxFogDensity = .024f;
        [SerializeField] Color hazeColor = new(.43f, .47f, .50f);
        [SerializeField, Min(0f)] float maxSmokeEmission = 12f;

        LocalizedFire fire;
        float baseVolume;
        bool originalFog;
        FogMode originalMode;
        Color originalColor;
        float originalDensity;
        bool applyingHaze;

        public float SmokeLevel { get; private set; }

        void Awake()
        {
            fire = GetComponent<LocalizedFire>();
            baseVolume = fireAudio.volume;
            originalFog = RenderSettings.fog;
            originalMode = RenderSettings.fogMode;
            originalColor = RenderSettings.fogColor;
            originalDensity = RenderSettings.fogDensity;
        }

        void OnEnable() => mission.Finished += EndExercise;

        void OnDisable()
        {
            mission.Finished -= EndExercise;
            fireAudio.Stop();
            if (smoke != null) smoke.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            RestoreFog();
        }

        void EndExercise(PracticeMission completed)
        {
            fireAudio.Stop();
            smoke.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            RestoreFog();
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (!mission.IsInteractionAllowed || mission.IsFinished || dt <= 0f) return;

            float strength = fire.Strength;
            if (fire.IsExtinguished)
            {
                if (fireAudio.isPlaying) fireAudio.Stop();
                if (smoke.isEmitting) smoke.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                SmokeLevel = Mathf.MoveTowards(SmokeLevel, 0f, dt / clearSeconds);
            }
            else
            {
                fireAudio.volume = baseVolume * Mathf.Sqrt(strength);
                if (!fireAudio.isPlaying) fireAudio.Play();

                var emission = smoke.emission;
                emission.rateOverTime = maxSmokeEmission * strength;
                if (!smoke.isPlaying) smoke.Play(false);
                SmokeLevel = Mathf.Min(1f, SmokeLevel + strength * dt / fillSeconds);
            }

            // The room bounds are authored without a collider interaction, using the viewer's position.
            Vector3 relative = room.transform.InverseTransformPoint(viewer.position) - room.center;
            Vector3 half = room.size * .5f;
            float margin = Mathf.Min(half.x - Mathf.Abs(relative.x), half.z - Mathf.Abs(relative.z));
            float inside = Mathf.Abs(relative.y) <= half.y ? Mathf.SmoothStep(0f, 1f, margin / 1.3f) : 0f;
            float density = SmokeLevel * inside * maxFogDensity;
            if (density > .0001f)
            {
                applyingHaze = true;
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.Exponential;
                RenderSettings.fogColor = hazeColor;
                RenderSettings.fogDensity = density;
            }
            else RestoreFog();
        }

        void RestoreFog()
        {
            if (!applyingHaze) return;
            applyingHaze = false;
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene() != gameObject.scene) return;
            RenderSettings.fog = originalFog;
            RenderSettings.fogMode = originalMode;
            RenderSettings.fogColor = originalColor;
            RenderSettings.fogDensity = originalDensity;
        }
    }
}
