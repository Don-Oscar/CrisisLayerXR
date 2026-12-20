using UnityEngine;

namespace CrisisLayerXR
{
    // Cada pieza conserva su Transform de autoría. El calor solo gobierna el aspecto.
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class FireDetail : MonoBehaviour
    {
        [SerializeField] LocalizedFire source;
        [SerializeField, Range(0f,.94f)] float threshold;
        [SerializeField, Range(0f,1f)] float seed;
        [SerializeField, Range(.2f,2f)] float speed = 1f;
        static readonly int Heat = Shader.PropertyToID("_Heat");
        static readonly int Seed = Shader.PropertyToID("_Seed");
        static readonly int Speed = Shader.PropertyToID("_Speed");
        MaterialPropertyBlock block;
        MeshRenderer sheet;
        float last = -1;

        void Awake()
        {
            sheet = GetComponent<MeshRenderer>();
            block = new MaterialPropertyBlock();
            sheet.enabled = false;
        }

        void LateUpdate()
        {
            float level = source && source.isActiveAndEnabled ? Mathf.InverseLerp(threshold,1f,source.FlameLevel) : 0f;
            if (level == last) return;
            last = level;
            sheet.enabled = level > 0f;
            if (!sheet.enabled) return;
            sheet.GetPropertyBlock(block);
            block.SetFloat(Heat,level);
            block.SetFloat(Seed,seed);
            block.SetFloat(Speed,speed);
            sheet.SetPropertyBlock(block);
        }

#if UNITY_EDITOR
        void OnValidate() => last = -1f;

        void OnDrawGizmosSelected()
        {
            if (Application.isPlaying) return;
            var previous = Gizmos.matrix;
            var color = Gizmos.color;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(1f,.49f,.06f,.95f);
            Gizmos.DrawWireCube(Vector3.up*.5f, new Vector3(1,1,.18f));
            Gizmos.matrix = previous;
            Gizmos.color = color;
        }
#endif

        void OnDisable()
        {
            if (sheet) sheet.enabled = false;
            last = -1;
        }
    }
}
