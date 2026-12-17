using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace CrisisLayerXR
{
    public sealed class PracticeMission : MonoBehaviour
    {
        [SerializeField] XRSimpleInteractable alarmButton;
        [SerializeField] AudioSource alarmAudio;
        [SerializeField] Renderer buttonFace;
        [SerializeField] Material alarmOnMaterial;
        [SerializeField] CabinetSequence cabinet;
        [SerializeField] LocalizedFire fire;
        [SerializeField] CharacterController player;
        [SerializeField] Renderer[] exitMarkers;
        [SerializeField] Material exitReadyMaterial;
        [SerializeField] Text heading;
        [SerializeField] Text checklist;

        bool routeShown;
        int lastProgress = -1;

        public bool AlarmActivated { get; private set; }
        public bool IsFinished { get; private set; }
        public bool ObjectivesComplete { get; private set; }
        public string ExitName { get; private set; }
        public string ResultChecklist { get; private set; }
        public bool IsInteractionAllowed { get; set; } = true;
        public event Action<PracticeMission> Finished;

        void OnEnable() => alarmButton.selectEntered.AddListener(ActivateAlarm);

        void OnDisable()
        {
            alarmButton.selectEntered.RemoveListener(ActivateAlarm);
            alarmAudio.Stop();
        }

        void ActivateAlarm(SelectEnterEventArgs args)
        {
            if (!IsInteractionAllowed || AlarmActivated || IsFinished) return;
            AlarmActivated = true;
            buttonFace.sharedMaterial = alarmOnMaterial;
            alarmAudio.Play();
            RefreshProgress();
        }

        void Update()
        {
            if (!IsFinished) RefreshProgress();
        }

        void RefreshProgress()
        {
            int progress = (AlarmActivated ? 1 : 0) | (cabinet.IsReady ? 2 : 0) | (fire.IsExtinguished ? 4 : 0);
            if (progress == lastProgress) return;
            lastProgress = progress;
            heading.text = !AlarmActivated ? "Activa la alarma en la estación"
                : !cabinet.IsReady ? "Abre el gabinete y tira de la palanca"
                : !fire.IsExtinguished ? "Controla el foco de práctica"
                : "Dirígete a la salida A o B";
            checklist.text = Checklist("Salida · por cruzar");
            if (progress == 7 && !routeShown)
            {
                routeShown = true;
                foreach (var marker in exitMarkers) marker.sharedMaterial = exitReadyMaterial;
            }
        }

        string Checklist(string exit) =>
            (AlarmActivated ? "Alarma · activada" : "Alarma · pendiente") + "\n" +
            (cabinet.IsReady ? "Gabinete · habilitado" : "Gabinete · pendiente") + "\n" +
            (fire.IsExtinguished ? "Foco · controlado" : "Foco · activo") + "\n" + exit;

        public void EnterExit(Collider visitor, string exitName)
        {
            if (!IsInteractionAllowed || IsFinished || visitor != player) return;

            IsFinished = true;
            ExitName = exitName;
            ObjectivesComplete = AlarmActivated && cabinet.IsReady && fire.IsExtinguished;
            alarmAudio.Stop();
            heading.text = ObjectivesComplete ? "PRÁCTICA COMPLETADA" : "PRÁCTICA CERRADA · OBJETIVOS PENDIENTES";
            heading.color = ObjectivesComplete ? new Color(.52f, 1f, .75f) : new Color(1f, .78f, .33f);
            ResultChecklist = Checklist("Salida " + exitName + " · registrada");
            checklist.text = ResultChecklist;
            Finished?.Invoke(this);
        }
    }
}
