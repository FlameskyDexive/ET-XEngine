using XEngine.Runtime;

namespace YIUIFramework
{
    /// <summary>
    /// VideoPlayer 数据绑定占位（XEngine 暂未提供通用视频组件，保留类定义以兼容既有绑定表）。
    /// </summary>
    [LabelText("VideoPlayer 视频播放器")]
    [AddComponentMenu("YIUIBind/Data/视频播放器 【VideoPlayer】 UIDataBindVideoPlayer")]
    public sealed class UIDataBindVideoPlayer : UIDataBindSelectBase
    {
        [SerializeField]
        [LabelText("可修改Enabled")]
        private bool m_ChangeEnabled = true;

        protected override int Mask()
        {
            return 1 << (int)EUIBindDataType.String;
        }

        protected override int SelectMax()
        {
            return 1;
        }

        protected override void OnValueChanged()
        {
            _ = this.m_ChangeEnabled;
        }
    }
}
