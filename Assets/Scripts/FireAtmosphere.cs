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
        [SerializeField] ParticleSystem ceilingSmoke;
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
            ResetAtmosphere();
        }

        void EndExercise(PracticeMission completed) => ResetAtmosphere();

        void ResetAtmosphere()
        {
            SmokeLevel = 0f;
            if (fireAudio) fireAudio.Stop();
            if (smoke) smoke.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (ceilingSmoke) ceilingSmoke.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            RestoreFog();
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (!mission.IsInteractionAllowed || mission.IsFinished || dt <= 0f) return;

            float strength = fire.Strength;
            if (fire.IsExtinguished)
            {
                if (fireAudio.isPlaying) fireAudio.Stop();
                if (smoke.isEmitting) smoke.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                if (ceilingSmoke && ceilingSmoke.isEmitting) ceilingSmoke.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                SmokeLevel = Mathf.MoveTowards(SmokeLevel, 0f, dt / clearSeconds);
            }
            else
            {
                fireAudio.volume = baseVolume * Mathf.Sqrt(fire.FlameLevel);
                if (fire.FlameLevel > 0f && !fireAudio.isPlaying) fireAudio.Play();

                var emission = smoke.emission;
                emission.rateOverTime = maxSmokeEmission * Mathf.Sqrt(strength);
                if (!smoke.isPlaying) smoke.Play(false);
                SmokeLevel = Mathf.Min(1f, SmokeLevel + Mathf.Lerp(.55f, 1f, strength) * dt / fillSeconds);
                if (ceilingSmoke && SmokeLevel > .25f)
                {
                    var upper = ceilingSmoke.emission;
                    upper.rateOverTime = maxSmokeEmission * .45f * Mathf.Sqrt(strength) *
                        Mathf.InverseLerp(.25f, .75f, SmokeLevel);
                    if (!ceilingSmoke.isPlaying) ceilingSmoke.Play(false);
                }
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
