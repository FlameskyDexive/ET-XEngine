using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Vector;

namespace YIUIFramework
{
    /// <summary>
    /// 按子物体自适应大小组件（适配 XEngine.Runtime.UI ILayoutGroupHost）。
    /// </summary>
    [AddComponentMenu("YIUIFramework/Widget/自适应大小To子物体 【ContentSizeFilterByChildren】")]
    public class ContentSizeFilterByChildren : UIBehaviour, ILayoutGroupHost
    {
        public enum FitMode
        {
            Width,
            Height,
            Both,
        }

        public enum SizeMode
        {
            Add,
            Max,
            RectAdd,
            RectMax,
        }

        [SerializeField]
        protected SizeMode m_Size = SizeMode.Add;

        [SerializeField]
        protected FitMode m_Fit = FitMode.Height;

        [SerializeField]
        protected float m_MaxSize = int.MaxValue;

        public FitMode fit { get => this.m_Fit; set => this.m_Fit = value; }
        public float maxSize { get => this.m_MaxSize; set => this.m_MaxSize = value; }

        public bool IgnoreLayout { get; set; }
        public float MinWidth => this.ComputeSize(true);
        public float PreferredWidth => this.ComputeSize(true);
        public float FlexibleWidth => -1f;
        public float MinHeight => this.ComputeSize(false);
        public float PreferredHeight => this.ComputeSize(false);
        public float FlexibleHeight => -1f;

        public void Arrange(Rect rect)
        {
            RectTransform rt = this.GetComponent<RectTransform>();
            if (rt == null)
            {
                return;
            }

            Float2 size = rt.SizeDelta;
            if (this.m_Fit == FitMode.Both || this.m_Fit == FitMode.Width)
            {
                float w = this.ComputeSize(true);
                if (w >= 0f) size.X = w;
            }

            if (this.m_Fit == FitMode.Both || this.m_Fit == FitMode.Height)
            {
                float h = this.ComputeSize(false);
                if (h >= 0f) size.Y = h;
            }

            rt.SizeDelta = size;
        }

        public override void GenerateMesh(UIMeshBuilder meshBuilder, in UIContext context)
        {
        }

        private float ComputeSize(bool isWidth)
        {
            if (this.GameObject == null)
            {
                return -1f;
            }

            float acc = 0f;
            bool isMax = this.m_Size == SizeMode.Max || this.m_Size == SizeMode.RectMax;
            foreach (GameObject child in this.GameObject.Children)
            {
                if (child == null || !child.Enabled)
                {
                    continue;
                }

                RectTransform childRt = child.GetComponent<RectTransform>();
                if (childRt == null)
                {
                    continue;
                }

                float v = isWidth ? childRt.SizeDelta.X : childRt.SizeDelta.Y;
                if (isMax)
                {
                    if (v > acc) acc = v;
                }
                else
                {
                    acc += v;
                }
            }

            return acc > this.m_MaxSize ? this.m_MaxSize : acc;
        }
    }
}
