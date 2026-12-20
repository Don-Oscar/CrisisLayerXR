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
        [SerializeField] LocalizedFire documents;
        [SerializeField] ParticleSystem paperSmoke;
        [SerializeField] AudioSource paperAudio;
        [SerializeField, Min(1f)] float fillSeconds = 40f;
        [SerializeField, Min(1f)] float clearSeconds = 11f;
        [SerializeField, Range(0f, .06f)] float maxFogDensity = .024f;
        [SerializeField] Color hazeColor = new(.43f, .47f, .50f);
        [SerializeField, Min(0f)] float maxSmokeEmission = 12f;

        [Header("Incendio extendido")]
        [SerializeField] LocalizedFire shelf;
        [SerializeField] ParticleSystem shelfSmoke;
        [SerializeField] AudioSource shelfAudio;
        [SerializeField] ParticleSystem haze;
        [SerializeField, Min(1f)] float saturationSeconds = 88f;
        [SerializeField, Range(.03f,.24f)] float denseFog = .20f;
        [SerializeField] Color denseColor = new Color(.245f, .197f, .167f);
        [SerializeField] Light[] overheads = System.Array.Empty<Light>();
        [SerializeField, Range(0f,1f)] float residualLight = .28f;
        float[] lampIntensity;
        [SerializeField] SmokeExposure exposure;
        [SerializeField] Light[] alarmLights = System.Array.Empty<Light>();
        [SerializeField] GameObject[] illuminatedCovers = System.Array.Empty<GameObject>();

        public float Saturation { get; private set; }
        float shelfVolume;
        LocalizedFire fire;
        float baseVolume, paperVolume;
        bool originalFog;
        FogMode originalMode;
        Color originalColor;
        float originalDensity;
        bool applyingHaze;

        public float SmokeLevel { get; private set; }

        void Awake()
        {
            fire = GetComponent<LocalizedFire>();
            lampIntensity = new float[overheads.Length];
            for(int i = 0; i < overheads.Length; i++)
                if (overheads[i]) lampIntensity[i] = overheads[i].intensity;
            baseVolume = fireAudio.volume;
            if (paperAudio) paperVolume = paperAudio.volume;
            if (shelfAudio) shelfVolume = shelfAudio.volume;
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
            SmokeLevel = Saturation = 0f;
            DimLights(0f);
            if (shelfAudio) shelfAudio.Stop();
            if (shelfSmoke) shelfSmoke.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (haze) haze.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            SetAlarm(false);
            if (fireAudio) fireAudio.Stop();
            if (paperAudio) paperAudio.Stop();
            if (paperSmoke) paperSmoke.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (smoke) smoke.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (ceilingSmoke) ceilingSmoke.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            RestoreFog();
        }

        static void UpdateSource(LocalizedFire focus, ParticleSystem plume, AudioSource audio,
            float volume, float rate)
        {
            if (!focus.HasStarted || focus.IsExtinguished)
            {
                if (audio.isPlaying) audio.Stop();
                if (plume.isEmitting) plume.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                return;
            }

            audio.volume = volume * Mathf.Sqrt(focus.FlameLevel);
            if (focus.FlameLevel > 0f && !audio.isPlaying) audio.Play();
            var emission = plume.emission;
            emission.rateOverTime = rate * Mathf.Sqrt(focus.Strength);
            if (!plume.isPlaying) plume.Play(false);
        }

        void SetAlarm(bool on)
        {
            foreach (var lamp in alarmLights)
                if (lamp) lamp.enabled = on;
            foreach (var cover in illuminatedCovers)
                if (cover && cover.activeSelf != on) cover.SetActive(on);
        }

        void DimLights(float amount)
        {
            float multiplier = Mathf.Lerp(1f, residualLight, amount);
            for (int i = 0; i < overheads.Length && i < lampIntensity.Length; i++)
                if (overheads[i]) overheads[i].intensity = lampIntensity[i] * multiplier;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (!mission.IsInteractionAllowed || mission.IsFinished || dt <= 0f) return;

            UpdateSource(fire, smoke, fireAudio, baseVolume, maxSmokeEmission);
            if (documents) UpdateSource(documents, paperSmoke, paperAudio, paperVolume, maxSmokeEmission * .76f);

            if (shelf) UpdateSource(shelf, shelfSmoke, shelfAudio, shelfVolume, maxSmokeEmission * .86f);
            SetAlarm(mission.AlarmActivated);
            float heat = fire.Strength + (documents ? documents.Strength : 0f) + (shelf ? shelf.Strength : 0f);
            float strength = Mathf.Clamp01(heat);
            // Slow accumulation over the whole room, independently of the initial smoke column.
            Saturation = strength > 0f
                ? Mathf.Min(1f, Saturation + Mathf.Clamp01(heat * .48f) * dt / saturationSeconds)
                : Mathf.MoveTowards(Saturation, 0f, dt / clearSeconds);
            if (haze)
            {
                if (strength > 0 && Saturation > .28f)
                {
                    var veil = haze.emission;
                    veil.rateOverTime = Mathf.Lerp(1, 10, Mathf.InverseLerp(.28f, 1f, Saturation));
                    if (!haze.isPlaying) haze.Play(false);
                }
                else if (haze.isEmitting) haze.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
            if (strength <= 0f)
            {
                if (ceilingSmoke && ceilingSmoke.isEmitting) ceilingSmoke.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                SmokeLevel = Mathf.MoveTowards(SmokeLevel, 0f, dt / clearSeconds);
            }
            else
            {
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
            float buildup = Mathf.InverseLerp(.22f, 1f, Saturation);
            float density = SmokeLevel * inside * Mathf.Lerp(maxFogDensity, denseFog, buildup * buildup);
            DimLights(buildup);
            if (density > .0001f)
            {
                applyingHaze = true;
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.Exponential;
                RenderSettings.fogColor = Color.Lerp(hazeColor, denseColor, buildup);
                RenderSettings.fogDensity = density;
            }
            else RestoreFog();

            // Resolve after all Update calls, so the final successful hit takes priority.
            if (exposure && heat > 0f)
                exposure.Accumulate(dt, SmokeLevel * (.7f + .3f * inside), Saturation, heat);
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
