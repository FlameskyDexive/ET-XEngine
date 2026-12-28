using System;
using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    /// <summary>
    /// 点击事件绑定
    /// 与按钮无关
    /// 只要是任何可以被射线检测的物体都可以响应点击事件
    /// </summary>
    [LabelText("点击 抬起<null>")]
    [AddComponentMenu("YIUIBind/Event/点击抬起 【ClickUp】 UIEventBindClickUp")]
    public class UIEventBindClickUp : UIEventBind, IPointerUpHandler
    {
        [SerializeField]
        [LabelText("可选组件")]
        private Selectable m_Selectable;

        public void OnPointerUp(PointerEventData eventData)
        {
            if (m_Selectable != null && !m_Selectable.Interactable)
            {
                return;
            }

            try
            {
                OnUIEvent(eventData);
            }
            catch (Exception e)
            {
                Logger.LogError(e);
                throw;
            }
        }

        protected override bool IsTaskEvent => false;

        [NonSerialized]
        private readonly List<EUIEventParamType> m_BaseFilterParamType = new();

        protected override List<EUIEventParamType> GetFilterParamType => m_BaseFilterParamType;

        public override void OnAddedToScene()
        {
            m_Selectable ??= GetComponent<Selectable>();
        }

        protected virtual void OnUIEvent(PointerEventData eventData)
        {
            m_UIEvent?.Invoke();
        }
    }
}