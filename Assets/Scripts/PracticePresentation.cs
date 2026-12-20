using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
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
        static int autoStartIndex = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetRetry() => autoStartIndex = -1;

        bool paused, begun, reloading;
        float previousTimeScale;
        bool interactionsWereEnabled, simulatorWasEnabled;

        void Awake()
        {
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
