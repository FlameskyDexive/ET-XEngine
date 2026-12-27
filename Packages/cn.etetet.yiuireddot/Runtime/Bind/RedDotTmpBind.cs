#if TextMeshPro
using TMPro;
using XEngine.Runtime;
using XEngine.Runtime;

namespace YIUIFramework
{
    [AddComponentMenu("YIUIFramework/红点/红点TMP绑定 【RedDotTextBind】")]
    public class RedDotTmpBind : RedDotBind
    {
        [PropertyOrder(int.MinValue)]
        [SerializeField]
        [LabelText("文本")]
        [EnableIf("@UIOperationHelper.CommonShowIf()")]
        private TextMeshProUGUI m_Text;

        protected override void ChangeText()
        {
            if (m_Text != null)
            {
                m_Text.text = Count.ToString();
            }
        }
    }
}
#endif