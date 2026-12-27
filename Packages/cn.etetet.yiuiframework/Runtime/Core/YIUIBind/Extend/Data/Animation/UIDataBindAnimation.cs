using XEngine.Runtime;

namespace YIUIFramework
{
    /// <summary>
    /// 动画数据绑定（适配 XEngine 原生 Animator，无旧版 Legacy Animation 组件）。
    /// </summary>
    [LabelText("动画")]
    [AddComponentMenu("YIUIBind/Data/动画 【Animation】 UIDataBindAnimation")]
    public sealed class UIDataBindAnimation : UIDataBindBool
    {
        [SerializeField]
        [LabelText("状态名称")]
        private string m_StateName = string.Empty;

        [SerializeField]
        [ReadOnly]
        [LabelText("动画控制器")]
        private Animator m_Animator;

        protected override void OnRefreshData()
        {
            base.OnRefreshData();
            this.m_Animator ??= this.GetComponent<Animator>();
        }

        protected override void OnValueChanged()
        {
            if (!UIOperationHelper.IsPlaying() || this.m_Animator == null || string.IsNullOrEmpty(this.m_StateName))
            {
                return;
            }

            if (this.GetResult())
            {
                this.m_Animator.Play(this.m_StateName);
            }
        }
    }
}
