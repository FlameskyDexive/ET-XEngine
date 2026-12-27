using System.Collections.Generic;
using XEngine.Runtime;

namespace YIUIFramework
{
    /// <summary>
    /// 按名称播放动画数据绑定（适配 XEngine 原生 Animator）。
    /// </summary>
    [LabelText("动画")]
    [AddComponentMenu("YIUIBind/Data/动画 【AnimationByName】 UIDataBindAnimationByName")]
    public sealed class UIDataBindAnimationByName : UIDataBindSelectBase
    {
        [SerializeField]
        [ReadOnly]
        [LabelText("动画控制器")]
        private Animator m_Animator;

        [SerializeField]
        [ReadOnly]
        [LabelText("当前所有可用动画")]
        private List<string> m_AllClipName = new();

        protected override int Mask()
        {
            return 1 << (int)EUIBindDataType.String;
        }

        protected override int SelectMax()
        {
            return 1;
        }

        protected override void OnRefreshData()
        {
            base.OnRefreshData();
            this.m_Animator ??= this.GetComponent<Animator>();
        }

        protected override void OnValueChanged()
        {
            if (!UIOperationHelper.IsPlaying() || this.m_Animator == null)
            {
                return;
            }

            string dataValue = this.GetFirstValue<string>();
            if (string.IsNullOrEmpty(dataValue))
            {
                return;
            }

            this.m_Animator.Play(dataValue);
        }
    }
}
