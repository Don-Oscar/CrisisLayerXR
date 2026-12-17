using UnityEngine;
using UnityEngine.UI;

namespace CrisisLayerXR
{
    [DisallowMultipleComponent]
    public sealed class CabinetAudioGuide : MonoBehaviour
    {
        const string VolumeKey = "CrisisLayerXR.Audio.Volume";
        const double PulseInterval = 1.65;
        const double PulseDuration = 0.28;

        [SerializeField] PracticeMission mission;
        [SerializeField] CabinetSequence cabinet;
        [SerializeField] AudioSource beaconAudio;
        [SerializeField] AudioSource menuMusic;
        [SerializeField] GameObject pulseVisual;
        [SerializeField] Slider volumeSlider;
        [SerializeField] Text volumeLabel;

        double nextPulse;
        double pulseEnds;
        bool guiding;
        bool menuClosed;
        bool volumeChanged;
        float previousListenerVolume;

        public float Volume { get; private set; }

        void OnEnable()
        {
            previousListenerVolume = AudioListener.volume;
            ApplyVolume(PlayerPrefs.GetFloat(VolumeKey, 1f));
            volumeSlider.SetValueWithoutNotify(Volume);
            volumeSlider.onValueChanged.AddListener(ChangeVolume);
            mission.Finished += EndExercise;
            pulseVisual.SetActive(false);
        }

        void Start()
        {
            // The practice menu pauses game time. A regular AudioSource still plays the motif.
            if (!mission.IsInteractionAllowed && !mission.IsFinished) menuMusic.Play();
        }

        void LateUpdate()
        {
            if (mission.IsFinished || !mission.IsInteractionAllowed) return;
            if (!menuClosed)
            {
                menuMusic.Stop();
                menuClosed = true;
                SaveVolume();
            }

            if (!mission.AlarmActivated || cabinet.HasOpened || cabinet.IsReady)
            {
                if (guiding) StopBeacon();
                return;
            }

            double now = Time.unscaledTimeAsDouble;
            if (!guiding || now >= nextPulse)
            {
                guiding = true;
                beaconAudio.Play();
                pulseVisual.SetActive(true);
                nextPulse = now + PulseInterval;
                pulseEnds = now + PulseDuration;
            }
            else if (pulseVisual.activeSelf && now >= pulseEnds) pulseVisual.SetActive(false);
        }

        void StopBeacon()
        {
            guiding = false;
            if (beaconAudio != null) beaconAudio.Stop();
            if (pulseVisual != null) pulseVisual.SetActive(false);
        }

        void EndExercise(PracticeMission completed)
        {
            StopBeacon();
            menuMusic.Stop();
        }

        void ChangeVolume(float value)
        {
            ApplyVolume(value);
            PlayerPrefs.SetFloat(VolumeKey, Volume);
            volumeChanged = true;
        }

        void ApplyVolume(float value)
        {
            Volume = Mathf.Clamp01(value);
            AudioListener.volume = Volume;
            volumeLabel.text = $"Volumen general · {Mathf.RoundToInt(Volume * 100f)} %";
        }

        void SaveVolume()
        {
            if (!volumeChanged) return;
            PlayerPrefs.Save();
            volumeChanged = false;
        }

        void OnDisable()
        {
            if (mission != null) mission.Finished -= EndExercise;
            if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(ChangeVolume);
            StopBeacon();
            if (menuMusic != null) menuMusic.Stop();
            SaveVolume();
            AudioListener.volume = previousListenerVolume;
        }
    }
}
