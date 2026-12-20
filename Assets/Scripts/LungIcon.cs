using UnityEngine;
using UnityEngine.UI;

namespace CrisisLayerXR
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LungIcon : MaskableGraphic
    {
        [SerializeField, Range(.01f, .10f)] float thickness = .045f;
        static readonly Vector2[] Outline = {
            new(.055f,.04f),new(.06f,.22f),new(.11f,.30f),new(.17f,.30f),
            new(.27f,.19f),new(.37f,.015f),new(.44f,-.18f),new(.44f,-.34f),
            new(.4f,-.39f),new(.28f,-.38f),new(.11f,-.31f),new(.055f,-.23f),
            new(.055f,.04f),new(.0f,.10f),new(.0f,.43f)
        };

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r = GetPixelAdjustedRect();
            float size = Mathf.Min(r.width, r.height);
            for (int side = -1; side <= 1; side += 2)
            {
                var scale = new Vector2(side * size, size);
                for (int i = 1; i < Outline.Length; i++)
                {
                    var a = r.center + Vector2.Scale(Outline[i-1], scale);
                    var b = r.center + Vector2.Scale(Outline[i], scale);
                    var along = (b-a).normalized * (size * thickness * .5f);
                    var normal = Vector2.Perpendicular(along);
                    int j = mesh.currentVertCount;
                    mesh.AddVert(a-along-normal, color, Vector2.zero);
                    mesh.AddVert(a-along+normal, color, Vector2.zero);
                    mesh.AddVert(b+along+normal, color, Vector2.zero);
                    mesh.AddVert(b+along-normal, color, Vector2.zero);
                    mesh.AddTriangle(j, j+1, j+2);
                    mesh.AddTriangle(j, j+2, j+3);
                }
            }
        }
    }
}
