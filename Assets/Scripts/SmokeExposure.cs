using UnityEngine;
using UnityEngine.UI;

namespace CrisisLayerXR
{
    // A gameplay reserve, not a physiological measurement.
    [DisallowMultipleComponent]
    public sealed class SmokeExposure : MonoBehaviour
    {
        [SerializeField] PracticeMission mission;
        [Header("Consumo simulado por segundo")]
        [SerializeField, Min(.01f)] float lightSmoke = .55f;
        [SerializeField, Min(.01f)] float denseSmoke = 1.45f;
        [Header("Avisos en porcentaje")]
        [SerializeField, Range(1, 99)] int amberAt = 45;
        [SerializeField, Range(1, 99)] int criticalAt = 20;
        [SerializeField] Color normal = new Color(.39f, 1f, .81f);
        [SerializeField] Color warning = new Color(1f, .68f, .08f);
        [SerializeField] Color danger = new Color(1f, .30f, .27f);
        [SerializeField] Text percent;
        [SerializeField] Image bar;

        public float Remaining { get; private set; } = 100f;
        public bool IsLow => Remaining <= amberAt;
        int last = -1;

        void Awake() => Display();

        public void Accumulate(float dt, float smoke, float saturation, float heat)
        {
            if (!isActiveAndEnabled || !mission.IsInteractionAllowed || mission.IsFinished ||
                dt <= 0f || heat <= 0f) return;

            float rate = Mathf.Lerp(lightSmoke, denseSmoke, saturation);
            float load = Mathf.Clamp01(smoke) * Mathf.Lerp(.58f, 1f, heat / 3f);
            Remaining = Mathf.Max(0f, Remaining - dt * load * rate);
            Display();
            mission.SetCritical(Remaining <= criticalAt);
            if (Remaining <= 0f) mission.LoseToSmoke();
        }

        void Display()
        {
            int value = Mathf.CeilToInt(Remaining);
            bar.rectTransform.anchorMax = new Vector2(Remaining / 100f, 1f);
            if (last == value) return;
            last = value;
            percent.text = value + "%";
            percent.color = bar.color = value <= criticalAt ? danger : value <= amberAt ? warning : normal;
        }
    }
}
