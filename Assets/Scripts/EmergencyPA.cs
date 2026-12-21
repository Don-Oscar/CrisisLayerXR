using UnityEngine;

namespace CrisisLayerXR
{
    // Leer la reserva después de que FireAtmosphere la actualice en LateUpdate.
    [DefaultExecutionOrder(200), DisallowMultipleComponent, RequireComponent(typeof(AudioSource))]
    public sealed class EmergencyPA : MonoBehaviour
    {
        [Header("Estado de la práctica")]
        [SerializeField] PracticeMission mission;
        [SerializeField] SmokeExposure reserve;
        [SerializeField] LocalizedFire bin;
        [SerializeField] LocalizedFire documents;
        [SerializeField] LocalizedFire shelf;

        [Header("Avisos por orden de prioridad")]
        [SerializeField] AudioClip papersBurning;
        [SerializeField] AudioClip shelfBurning;
        [SerializeField] AudioClip lowOxygen;
        [SerializeField] AudioClip evacuate;

        [Header("Volumen durante la locución")]
        [SerializeField] AudioSource alarm;
        [SerializeField] AudioSource beacon;
        [SerializeField, Range(0, 1)] float signalGain = .32f;

        enum Alert { None, Papers, Shelf, Low, Critical }
        Alert announced;
        AudioSource speaker;
        float alarmVolume, beaconVolume;
        bool attenuated;

        void Awake()
        {
            speaker = GetComponent<AudioSource>();
            if (!mission || !reserve || !bin || !documents || !shelf)
            {
                Debug.LogError("Megafonía sin referencias de la práctica.", this);
                enabled = false;
            }
        }

        void OnEnable()
        {
            if (mission) mission.Finished += Finish;
        }

        void OnDisable()
        {
            if (mission) mission.Finished -= Finish;
            Silence();
        }

        void Finish(PracticeMission _) => Silence();

        void LateUpdate()
        {
            if (!mission.IsInteractionAllowed || mission.IsFinished || Time.timeScale == 0f)
            {
                Silence();
                return;
            }

            bool papersActive = documents.FlameLevel > 0f;
            bool shelfActive = shelf.FlameLevel > 0f;
            if (bin.IsExtinguished && !papersActive && !shelfActive)
            {
                Silence();
                return;
            }

            // Un aviso urgente sustituye al anterior sin acumular mensajes pendientes.
            if (mission.Critical) Announce(Alert.Critical, evacuate);
            else if (reserve.IsLow) Announce(Alert.Low, lowOxygen);
            else if (shelfActive) Announce(Alert.Shelf, shelfBurning);
            else if (papersActive) Announce(Alert.Papers, papersBurning);

            if ((announced == Alert.Papers && !papersActive) ||
                (announced == Alert.Shelf && !shelfActive)) Silence();
            else if (attenuated && !speaker.isPlaying) RestoreSignals();
        }

        void Announce(Alert next, AudioClip clip)
        {
            if (next <= announced) return;
            announced = next;
            Silence();
            if (!clip || !speaker.isActiveAndEnabled) return;

            if (alarm) { alarmVolume = alarm.volume; alarm.volume *= signalGain; }
            if (beacon) { beaconVolume = beacon.volume; beacon.volume *= signalGain; }
            attenuated = true;
            speaker.clip = clip;
            speaker.Play();
        }

        void Silence()
        {
            if (!attenuated) return;
            if (speaker) speaker.Stop();
            RestoreSignals();
        }

        void RestoreSignals()
        {
            if (alarm) alarm.volume = alarmVolume;
            if (beacon) beacon.volume = beaconVolume;
            attenuated = false;
        }
    }
}
