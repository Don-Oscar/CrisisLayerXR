using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

namespace CrisisLayerXR
{
    public sealed class PracticePresentation : MonoBehaviour
    {
        [SerializeField] PracticeMission mission;
        [SerializeField] XRInteractionManager interactions;
        [SerializeField] XRDeviceSimulator simulator;
        [SerializeField] GameObject gameplayHud;
        [SerializeField] GameObject intro;
        [SerializeField] GameObject results;
        [SerializeField] Button startButton;
        [SerializeField] Button retryButton;
        [SerializeField] Text resultTitle;
        [SerializeField] Text resultDetails;

        [Header("Derrota por humo")]
        [SerializeField] GameObject defeat;
        [SerializeField] Button restartButton;
        [SerializeField] Button menuButton;
        [SerializeField] Text defeatSummary;

        [Header("Ayuda del simulador")]
        [SerializeField] Text simulatorHint;
        [SerializeField] ExtinguisherDischarge extinguisher;
        [SerializeField] string selectController = "Pulsa Y y luego usa WASD para caminar";
        [SerializeField] string rightRotate = "Derecho · R para mover · G para agarrar";
        [SerializeField] string rightMove = "Derecho · R para girar · G para agarrar";
        [SerializeField] string leftRotate = "Izquierdo · R para mover · G para agarrar";
        [SerializeField] string leftMove = "Izquierdo · R para girar · G para agarrar";
        [SerializeField] string bothHands = "Ambos mandos · WASD para caminar";
        [SerializeField] string holding = "G + clic izquierdo · Alcance {0} m";
        [SerializeField] string missed = "Revisa la puntería y la distancia";
        [SerializeField] string hitting = "La descarga alcanza el fuego";
        [SerializeField] string controlled = "Foco apagado · Suelta el clic";
        [SerializeField] string empty = "Sin carga · Busca la salida A o B";
        XRGrabInteractable grab;
        string dischargeHint;
        static int autoStartIndex = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetRetry() => autoStartIndex = -1;

        bool paused, begun, reloading;
        float previousTimeScale;
        bool interactionsWereEnabled, simulatorWasEnabled;

        void Awake()
        {
            if (extinguisher)
            {
                grab = extinguisher.GetComponent<XRGrabInteractable>();
                dischargeHint = holding.Replace("{0}", extinguisher.SuppressionRange.ToString("0.#"));
            }
            mission.IsInteractionAllowed = false;
            mission.Finished += ShowResult;
            startButton.onClick.AddListener(Begin);
            retryButton.onClick.AddListener(Repeat);
            if (defeat) defeat.SetActive(false);
            if (restartButton) restartButton.onClick.AddListener(Restart);
            if (menuButton) menuButton.onClick.AddListener(Repeat);
            PauseForMenu();
        }

        void Start()
        {
            if (autoStartIndex < 0 || autoStartIndex != gameObject.scene.buildIndex) return;
            autoStartIndex = -1;
            Begin();
        }

        void OnDestroy()
        {
            mission.Finished -= ShowResult;
            startButton.onClick.RemoveListener(Begin);
            retryButton.onClick.RemoveListener(Repeat);
            if (restartButton) restartButton.onClick.RemoveListener(Restart);
            if (menuButton) menuButton.onClick.RemoveListener(Repeat);
            if (paused) Time.timeScale = previousTimeScale;
        }

        void Update()
        {
            if (!paused || Keyboard.current?.enterKey.wasPressedThisFrame != true) return;
            if (!begun) Begin();
            else if (mission.LostToSmoke) Restart();
            else if (mission.IsFinished) Repeat();
        }

        void LateUpdate()
        {
            if (paused || !simulatorHint || !simulator || !simulator.isActiveAndEnabled) return;
            string message = GetSimulatorHint();
            if (simulatorHint.text != message) simulatorHint.text = message;
        }

        string GetSimulatorHint()
        {
            if (grab && grab.isSelected && extinguisher)
            {
                if (extinguisher.RemainingSeconds <= 0f) return empty;
                if (extinguisher.IsDischarging)
                {
                    var target = extinguisher.CurrentTarget;
                    if (target && target.IsExtinguished) return controlled;
                    return target && target.HasStarted ? hitting : missed;
                }
                return dischargeHint;
            }

            // WASD mueve al jugador mediante el eje del mando seleccionado.
            bool right = simulator.manipulatingRightController;
            bool left = simulator.manipulatingLeftController;
            if (left && right) return bothHands;
            if (!left && !right) return selectController;
            bool rotating = simulator.mouseTransformationMode == XRDeviceSimulator.TransformationMode.Rotate;
            if (right) return rotating ? rightRotate : rightMove;
            return rotating ? leftRotate : leftMove;
        }

        void Begin()
        {
            if (begun) return;
            begun = true;
            intro.SetActive(false);
            gameplayHud.SetActive(true);
            mission.IsInteractionAllowed = true;
            Time.timeScale = previousTimeScale;
            interactions.enabled = interactionsWereEnabled;
            simulator.enabled = simulatorWasEnabled;
            paused = false;
        }

        void ShowResult(PracticeMission finishedMission)
        {
            mission.IsInteractionAllowed = false;
            if (finishedMission.LostToSmoke && defeat)
            {
                defeatSummary.text = finishedMission.ResultChecklist;
                PauseForMenu();
                results.SetActive(false);
                defeat.SetActive(true);
                return;
            }
            resultTitle.text = finishedMission.Evacuated ? "Evacuación preventiva" : finishedMission.ObjectivesComplete
                ? "Práctica completada"
                : "Práctica cerrada antes de terminar";
            resultTitle.color = finishedMission.ObjectivesComplete
                ? new Color(.48f, 1f, .74f)
                : new Color(1f, .80f, .47f);
            resultDetails.text = finishedMission.ResultChecklist;
            PauseForMenu();
            results.SetActive(true);
        }

        void PauseForMenu()
        {
            if (paused) return;
            paused = true;
            previousTimeScale = Time.timeScale;
            interactionsWereEnabled = interactions.enabled;
            simulatorWasEnabled = simulator.enabled;
            Time.timeScale = 0;
            interactions.enabled = false;
            simulator.enabled = false;
            gameplayHud.SetActive(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void Repeat() => Reload(false);
        void Restart() => Reload(true);

        void Reload(bool startImmediately)
        {
            if (!mission.IsFinished || reloading) return;
            int sceneIndex = gameObject.scene.buildIndex;
            if (sceneIndex < 0)
            {
                resultDetails.text = mission.ResultChecklist + "\n\nAgrega esta escena a la lista de compilación para repetir.";
                return;
            }

            autoStartIndex = startImmediately ? sceneIndex : -1;
            reloading = true;
            if (restartButton) restartButton.interactable = false;
            if (menuButton) menuButton.interactable = false;
            retryButton.interactable = false;
            SceneManager.LoadSceneAsync(sceneIndex);
        }
    }
}
