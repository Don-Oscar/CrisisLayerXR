using UnityEngine;
using UnityEngine.UI;

namespace CrisisLayerXR
{
    [RequireComponent(typeof(Text))]
    public sealed class MugSignal : MonoBehaviour
    {
        Text label;
        float hideAt;

        void Awake()
        {
            label = GetComponent<Text>();
            label.enabled = false;
        }

        public void Show(string message, float seconds)
        {
            label.text = message;
            label.enabled = true;
            hideAt = Time.time + seconds;
        }

        void Update()
        {
            if (label.enabled && Time.time >= hideAt) label.enabled = false;
        }
    }
}
