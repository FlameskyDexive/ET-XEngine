using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Vector;

namespace YIUIFramework
{
    /// <summary>
    /// 圆形/三角遮罩（原生 XEngine UIBehaviour/VertexHelper 实现）。
    /// </summary>
    public class UICircle : Graphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            Float2 size = RectTransform.LocalRect.Size;
            Float2 pivot = RectTransform.Pivot;
            Color clear = new Color(0f, 0f, 0f, 0f);

            vh.AddVert(new Float3(pivot.X * size.X, pivot.Y * size.Y, 0f), clear, Float2.Zero);
            vh.AddVert(new Float3((pivot.X - 0.5f) * size.X, (pivot.Y - 0.5f) * size.Y, 0f), clear, Float2.Zero);
            vh.AddVert(new Float3((pivot.X + 0.5f) * size.X, (pivot.Y - 0.5f) * size.Y, 0f), clear, Float2.Zero);
            vh.AddTriangle(0, 1, 2);
        }
    }
}
