using UnityEngine;

namespace CrisisLayerXR
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class PracticeExit : MonoBehaviour
    {
        [SerializeField] PracticeMission mission;
        [SerializeField] string exitName;

        void OnTriggerEnter(Collider other) => mission.EnterExit(other, exitName);
    }
}
