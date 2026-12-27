using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    /// <summary>
    /// 不可见的透明矩形区域，用于阻挡 XGUI 射线投射。
    /// </summary>
    [AddComponentMenu("YIUIFramework/Widget/阻挡UI 【UIBlock】")]
    public class UIBlock : Graphic
    {
        public UIBlock()
        {
            this.RaycastTarget = true;
        }

        public override void GenerateMesh(UIMeshBuilder meshBuilder, in UIContext context)
        {
            // 不生成任何几何顶点，仅参与射线拦截。
        }
    }
}
