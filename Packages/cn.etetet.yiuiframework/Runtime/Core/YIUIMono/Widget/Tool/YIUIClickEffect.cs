using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Vector;

namespace YIUIFramework
{
    /// <summary>
    /// 点击按钮影响组件大小（基于 XEngine.XGUI UITween，零 DOTween 依赖）。
    /// </summary>
    [AddComponentMenu("YIUIFramework/Widget/点击动画 【YIUIClickEffect】")]
    public class YIUIClickEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Tooltip("被影响的目标")]
        public RectTransform targetTsf;

        [Tooltip("变化大小 (倍数)")]
        public float scaleValue = 0.9f;

        [Tooltip("变小时间")]
        public float scaleTime = 0;

        [Tooltip("变大时间")]
        public float popTime = 0;

        private Button m_button;
        private Float3 targetScale;
        private Float3 atScale;

        public UIEase ease = UIEase.OutElastic;

        public override void Start()
        {
            this.m_button = this.GetComponent<Button>();
            if (this.targetTsf == null)
            {
                this.targetTsf = this.GameObject?.GetComponent<RectTransform>();
            }

            if (this.targetTsf != null)
            {
                this.atScale = this.targetTsf.LocalScale;
                this.targetScale = this.atScale * this.scaleValue;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (this.targetTsf == null)
            {
                return;
            }

            if (this.m_button != null && (!this.m_button.Enabled || !this.m_button.Interactable))
            {
                return;
            }

            UITween.ScaleTo(this.targetTsf.GameObject, this.targetScale, this.scaleTime, this.ease);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (this.targetTsf == null)
            {
                return;
            }

            UITween.ScaleTo(this.targetTsf.GameObject, this.atScale, this.popTime, this.ease);
        }
    }
}
