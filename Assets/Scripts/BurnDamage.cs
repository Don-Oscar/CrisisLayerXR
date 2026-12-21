using UnityEngine;

namespace CrisisLayerXR
{
    // Cosmetic damage only. Extinguishing the source cools the edges but preserves the scorch.
    public sealed class BurnDamage : MonoBehaviour
    {
        [SerializeField] LocalizedFire source;
        [SerializeField, Min(.1f)] float burnSeconds = 13f;
        [SerializeField, Min(.1f)] float coolSeconds = 1.6f;
        [SerializeField] Renderer[] marks;
        [SerializeField] Renderer[] contents;
        [SerializeField] Transform[] curledPages;
        [SerializeField] ParticleSystem ash;
        [SerializeField] Color burntTint = new Color(.095f, .056f, .038f);
        [SerializeField, Min(.1f)] float reach = 1.15f;

        public float Damage { get; private set; }
        public float Heat { get; private set; }

        static readonly int Amount = Shader.PropertyToID("_Damage");
        static readonly int Temperature = Shader.PropertyToID("_Heat");
        static readonly int Tint = Shader.PropertyToID("_BaseColor");
        [Header("Brasas en las superficies")]
        [SerializeField] Color emberColor = new Color(1f,.42f,.035f);
        [SerializeField, Range(0f,4f)] float emissionStrength = 1.6f;
        static readonly int Emission = Shader.PropertyToID("_EmissionColor");
        MaterialPropertyBlock block;
        Quaternion[] startRotation;
        Color[] original;
        float[] stains;
        bool[] hasEmbers;
        bool started;

        void Awake()
        {
            block = new MaterialPropertyBlock();
            original = new Color[contents.Length];
            stains = new float[contents.Length];
            hasEmbers = new bool[contents.Length];
            startRotation = new Quaternion[curledPages.Length];
            for (int i = 0; i < contents.Length; i++)
            {
                if (!contents[i]) continue;
                var mat = contents[i].sharedMaterial;
                original[i] = mat.GetColor(Tint);
                hasEmbers[i] = mat.IsKeywordEnabled("_EMISSION");
                if (!hasEmbers[i]) continue;
                contents[i].GetPropertyBlock(block);
                block.SetColor(Emission, Color.black);
                contents[i].SetPropertyBlock(block);
            }
            for (int i = 0; i < curledPages.Length; i++)
                if (curledPages[i]) startRotation[i] = curledPages[i].localRotation;
            foreach (var r in marks) if (r) r.enabled = false;
            if (ash) ash.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        void LateUpdate()
        {
            float flame = source.FlameLevel;
            if (Time.deltaTime <= 0f)
            {
                if (ash && ash.isPlaying) ash.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                return;
            }
            if (flame <= 0 && Heat <= 0) return;
            if (!started)
            {
                started = true;
                foreach (var r in marks) if (r) r.enabled = true;
                if (ash) ash.Play(false);
            }
            if (flame <= 0 && ash && ash.isEmitting) ash.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            float previousDamage = Damage;
            float previousHeat = Heat;
            Damage = Mathf.Clamp01(Damage + Time.deltaTime * flame / burnSeconds);
            Heat = Mathf.MoveTowards(Heat, flame, Time.deltaTime / coolSeconds);
            if (Damage != previousDamage)
            {
                for (int i = 0; i < curledPages.Length; i++)
                {
                    if (curledPages[i])
                        curledPages[i].localRotation = startRotation[i] * Quaternion.Euler(-Damage * (8f + i * 4f), 0, 0);
                }
            }
            if (Damage != previousDamage || Heat != previousHeat)
            {
                foreach (var r in marks)
                {
                    if (!r) continue;
                    r.GetPropertyBlock(block);
                    block.SetFloat(Amount, Damage);
                    block.SetFloat(Temperature, Heat);
                    r.SetPropertyBlock(block);
                }
            }

            Vector3 origin = source.Flames.transform.position;
            Color linearEmber = emberColor.linear;
            // Movable props that leave the affected area keep their existing burn level.
            for (int i = 0; i < contents.Length; i++)
            {
                var r = contents[i];
                if (!r) continue;
                // Una superficie ya carbonizada sin emisión conserva el tinte final.
                // Las brasas sí dependen de la posición y del pulso, incluso con daño máximo.
                if (!hasEmbers[i] && stains[i] >= 1f) continue;
                float distance = Vector3.Distance(r.bounds.center, origin);
                float local = 1f - Mathf.SmoothStep(0f, 1f, distance / reach);
                if (local <= 0f && stains[i] == 0f) continue;
                float previousStain = stains[i];
                if (flame > 0f && stains[i] < 1f)
                    stains[i] = Mathf.Min(1f, stains[i] + Time.deltaTime * flame * local / burnSeconds);
                if (!hasEmbers[i] && previousStain == stains[i]) continue;
                r.GetPropertyBlock(block);
                if (previousStain != stains[i])
                    block.SetColor(Tint, Color.Lerp(original[i], burntTint, Mathf.Sqrt(stains[i])));
                if (hasEmbers[i])
                {
                    float pulse = .84f + .16f * Mathf.Sin(Time.time * 7f + i * 2.26f);
                    float glow = Heat * local * Mathf.Clamp01(stains[i] * 6f) * pulse * emissionStrength;
                    block.SetColor(Emission, linearEmber * glow);
                }
                r.SetPropertyBlock(block);
            }
        }
    }
}
