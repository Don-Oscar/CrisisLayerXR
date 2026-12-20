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
        [SerializeField] LocalizedFire documents;
        [SerializeField] LocalizedFire shelf;
        [SerializeField] CharacterController player;
        [SerializeField] Renderer[] exitMarkers;
        [SerializeField] Material exitReadyMaterial;
        [SerializeField] Text heading;
        [SerializeField] Text checklist;

        bool routeShown;
        int lastProgress = -1;

        public bool AlarmActivated { get; private set; }
        public bool LostToSmoke { get; private set; }
        public bool Evacuated { get; private set; }
        public bool Critical { get; private set; }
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

        bool ShelfInvolved => shelf && shelf.HasStarted;
        bool AllClear => fire.IsExtinguished && (!documents || documents.IsExtinguished)
            && (!ShelfInvolved || shelf.IsExtinguished);

        public void SetCritical(bool critical)
        {
            if (!IsFinished && Critical != critical)
            {
                Critical = critical;
                RefreshProgress();
            }
        }

        string FireStatus()
        {
            if (ShelfInvolved)
            {
                int done = (fire.IsExtinguished ? 1 : 0) + (documents.IsExtinguished ? 1 : 0) + (shelf.IsExtinguished ? 1 : 0);
                return $"Focos · {done}/3 controlados";
            }
            if (!documents) return fire.IsExtinguished ? "Foco · controlado" : "Foco · activo";
            if (AllClear) return "Focos · 2/2 controlados";
            if (documents.IsExtinguished) return "1/2 · Falta la papelera";
            if (fire.IsExtinguished) return "1/2 · Faltan los papeles";
            if (documents.Spreading) return "Chispas en los papeles";
            return documents.HasStarted ? "Focos · 0/2 controlados" : "Foco · papelera";
        }

        void RefreshProgress()
        {
            int progress = (AlarmActivated ? 1 : 0) | (cabinet.IsReady ? 2 : 0)
                | (fire.IsExtinguished ? 4 : 0) | (documents && documents.Spreading ? 8 : 0)
                | (documents && documents.HasStarted ? 16 : 0) | (documents && documents.IsExtinguished ? 32 : 0)
                | (ShelfInvolved ? 64 : 0) | (shelf && shelf.IsExtinguished ? 128 : 0)
                | (Critical ? 256 : 0);
            if (progress == lastProgress) return;
            lastProgress = progress;
            heading.text = Critical && !AllClear ? "Evacúa por A o B"
                : !AlarmActivated ? "Activa la alarma en la estación"
                : !cabinet.IsReady ? "Abre el gabinete y tira de la palanca"
                : AllClear ? "Dirígete a la salida A o B"
                : ShelfInvolved && !shelf.IsExtinguished ? "Arde la repisa"
                : fire.IsExtinguished ? "Controla los papeles"
                : documents && documents.HasStarted && !documents.IsExtinguished ? "Controla ambos focos"
                : "Controla la papelera";
            checklist.text = Checklist("Salida · por cruzar");
            if (AlarmActivated && cabinet.IsReady && AllClear && !routeShown)
            {
                routeShown = true;
                foreach (var marker in exitMarkers) marker.sharedMaterial = exitReadyMaterial;
            }
        }

        string Checklist(string exit) =>
            (AlarmActivated ? "Alarma · activada" : "Alarma · pendiente") + "\n" +
            (cabinet.IsReady ? "Gabinete · habilitado" : "Gabinete · pendiente") + "\n" +
            FireStatus() + "\n" + exit;

        public void LoseToSmoke()
        {
            if (!IsInteractionAllowed || IsFinished || AllClear) return;
            LostToSmoke = true;
            IsFinished = true;
            alarmAudio.Stop();
            ResultChecklist = Checklist("Salida · sin registrar");
            Finished?.Invoke(this);
        }

        public void EnterExit(Collider visitor, string exitName)
        {
            if (!IsInteractionAllowed || IsFinished || visitor != player) return;

            IsFinished = true;
            ExitName = exitName;
            ObjectivesComplete = AlarmActivated && cabinet.IsReady && AllClear;
            Evacuated = !ObjectivesComplete && Critical && !AllClear;
            alarmAudio.Stop();
            heading.text = Evacuated ? "EVACUACIÓN PREVENTIVA" : ObjectivesComplete ? "PRÁCTICA COMPLETADA" : "PRÁCTICA CERRADA · OBJETIVOS PENDIENTES";
            heading.color = ObjectivesComplete ? new Color(.52f, 1f, .75f) : new Color(1f, .78f, .33f);
            ResultChecklist = Checklist("Salida " + exitName + " · registrada");
            checklist.text = ResultChecklist;
            Finished?.Invoke(this);
        }
    }
}
