using System;
using XEngine.Runtime;
using XEngine.Runtime;

namespace YIUIFramework
{
    [Serializable]
    [LabelText("UI位置")]
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("YIUIBind/Data/UI位置 【RectPos2】 UIDataBindRectPos2 s")]
    public class UIDataBindRectPos2 : UIDataBindSelectBase
    {
        protected override int Mask()
        {
            return 1 << (int)EUIBindDataType.Vector2;
        }

        protected override int SelectMax()
        {
            return 1;
        }

        [SerializeField]
        [ReadOnly]
        [Required("必须有此组件")]
        [LabelText("UI变换组件")]
        private RectTransform m_RectTransform;

        [SerializeField]
        [LabelText("使用局部坐标否则世界坐标")]
        private bool m_LocalPosition = true;

        protected override void OnRefreshData()
        {
            base.OnRefreshData();
            m_RectTransform ??= GetComponent<RectTransform>();
        }

        protected override void OnValueChanged()
        {
            if (m_RectTransform == null) return;

            var dataValue = GetFirstValue<Vector2>();

            if (m_LocalPosition)
            {
                m_RectTransform.LocalPosition = new Float3(dataValue.X, dataValue.Y, m_RectTransform.LocalPosition.Z);
            }
            else
            {
                m_RectTransform.Transform.Position = new Float3(dataValue.X, dataValue.Y, m_RectTransform.Transform.Position.Z);
            }
        }
    }
}
