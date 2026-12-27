using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Vector;

namespace YIUIFramework
{
    /// <summary>
    /// 多边形 UI 射线阻挡组件（纯 C# 点在多边形内判定，无 2D 物理依赖）。
    /// </summary>
    [AddComponentMenu("YIUIFramework/Widget/阻挡UI多边形 【UIBlockPolygon】")]
    public sealed class UIBlockPolygon : Graphic
    {
        [SerializeField]
        public Float2[] Points = System.Array.Empty<Float2>();

        public UIBlockPolygon()
        {
            this.RaycastTarget = true;
        }

        public override void GenerateMesh(UIMeshBuilder meshBuilder, in UIContext context)
        {
            // 不生成任何几何顶点，仅参与射线拦截。
        }

        public bool ContainsPoint(Float2 localPoint)
        {
            Float2[] pts = this.Points;
            if (pts == null || pts.Length < 3)
            {
                return true;
            }

            bool inside = false;
            int j = pts.Length - 1;
            for (int i = 0; i < pts.Length; j = i++)
            {
                bool intersects = ((pts[i].Y > localPoint.Y) != (pts[j].Y > localPoint.Y)) &&
                    (localPoint.X < (pts[j].X - pts[i].X) * (localPoint.Y - pts[i].Y) / ((pts[j].Y - pts[i].Y) + 1e-6f) + pts[i].X);
                if (intersects)
                {
                    inside = !inside;
                }
            }

            return inside;
        }
    }
}
