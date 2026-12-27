using XEngine.Runtime;
using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    [RequireComponent(typeof(Text))]
    [LabelText("Text 文本")]
    [AddComponentMenu("YIUIBind/Data/文本 【Text】 UIDataBindText")]
    public sealed class UIDataBindText : UIDataBindTextBase
    {
        [SerializeField]
        [ReadOnly]
        [Required("必须有此组件")]
        [LabelText("文本")]
        private Text m_Text;

        protected override void OnInit()
        {
            m_Text ??= GetComponent<Text>();
            if (m_Text == null)
            {
                Logger.LogError($"{GameObject.Name} 错误没有 Text 组件");
                return;
            }

            if (!m_ChangeEnabled && !m_Text.Enabled)
            {
                Logger.LogError($"{GameObject.Name} 当前文本禁止修改Enabled 且当前处于隐藏状态 可能会出现问题 请检查");
            }
        }

        protected override void SetEnabled(bool value)
        {
            if (m_Text == null) return;
            m_Text.Enabled = value;
        }

        protected override void SetText(string value)
        {
            if (m_Text == null) return;
            m_Text.Text = value;
        }

        protected override bool ExistText()
        {
            return m_Text != null;
        }
    }
}