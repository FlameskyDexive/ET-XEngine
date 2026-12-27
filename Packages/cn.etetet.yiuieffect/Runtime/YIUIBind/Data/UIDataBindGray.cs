using XEngine.Runtime;

namespace YIUIFramework
{
    [LabelText("置灰")]
    [RequireComponent(typeof(UIEffect))]
    [AddComponentMenu("YIUIBind/Data/置灰 【Gray】 UIDataBindGray")]
    public sealed class UIDataBindGray : UIDataBindBool
    {
        [SerializeField]
        [Range(0, 1)]
        [LabelText("启用时灰度值")]
        private float m_EnabledGray = 1f;

        [SerializeField]
        [Range(0, 1)]
        [LabelText("禁用时灰度值")]
        private float m_DisabledGray = 0f;

        [SerializeField]
        [ReadOnly]
        [Required("必须有此组件")]
        [LabelText("UI灰度")]
        private UIEffect m_Grayscale;

        protected override void OnRefreshData()
        {
            base.OnRefreshData();
            this.m_Grayscale ??= this.GetComponent<UIEffect>();
            if (this.m_Grayscale != null)
            {
                this.m_Grayscale.toneFilter = ToneFilter.Grayscale;
            }
        }

        protected override void OnValueChanged()
        {
            if (this.m_Grayscale == null)
            {
                return;
            }

            this.m_Grayscale.toneIntensity = this.GetResult() ? this.m_EnabledGray : this.m_DisabledGray;
            this.m_Grayscale.SetMaterialDirty();
        }
    }
}
