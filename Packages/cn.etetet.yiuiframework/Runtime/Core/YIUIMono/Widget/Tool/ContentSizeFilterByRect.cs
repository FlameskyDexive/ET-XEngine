using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    /// <summary>
    /// 按自身 Rect 暴露布局尺寸的组件（适配 XEngine.Runtime.UI ILayoutElementHost）。
    /// </summary>
    [AddComponentMenu("YIUIFramework/Widget/自适应大小 【ContentSizeFilterByRect】")]
    public class ContentSizeFilterByRect : UIBehaviour, ILayoutElementHost
    {
        public enum FitMode
        {
            Width,
            Height,
            Both,
        }

        [SerializeField]
        protected FitMode m_Fit = FitMode.Both;

        public FitMode fit { get => this.m_Fit; set => this.m_Fit = value; }

        public bool IgnoreLayout { get; set; }
        public float MinWidth => this.PreferredWidth;
        public float PreferredWidth
        {
            get
            {
                if (this.m_Fit != FitMode.Both && this.m_Fit != FitMode.Width) return -1f;
                RectTransform rt = this.GetComponent<RectTransform>();
                return rt != null ? rt.LocalRect.Size.X : -1f;
            }
        }
        public float FlexibleWidth => -1f;
        public float MinHeight => this.PreferredHeight;
        public float PreferredHeight
        {
            get
            {
                if (this.m_Fit != FitMode.Both && this.m_Fit != FitMode.Height) return -1f;
                RectTransform rt = this.GetComponent<RectTransform>();
                return rt != null ? rt.LocalRect.Size.Y : -1f;
            }
        }
        public float FlexibleHeight => -1f;

        public override void GenerateMesh(UIMeshBuilder meshBuilder, in UIContext context)
        {
        }
    }
}
