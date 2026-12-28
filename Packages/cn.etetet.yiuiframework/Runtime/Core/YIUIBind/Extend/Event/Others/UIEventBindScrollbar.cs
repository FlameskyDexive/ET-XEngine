using System;
using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    [InfoBox("提示: 可用事件参数 <参数1:float(当前滚动值 0-1)>")]
    [LabelText("滚动条<Float>")]
    [RequireComponent(typeof(Scrollbar))]
    [AddComponentMenu("YIUIBind/Event/滚动条 【Scrollbar】 UIEventBindScrollbar")]
    public class UIEventBindScrollbar : UIEventBind
    {
        [SerializeField]
        [ReadOnly]
        [Required("必须有此组件")]
        [LabelText("滚动条")]
        private Scrollbar m_Scrollbar;

        protected override bool IsTaskEvent => false;

        [NonSerialized]
        private readonly List<EUIEventParamType> m_FilterParamType = new()
        {
            EUIEventParamType.Float
        };

        protected override List<EUIEventParamType> GetFilterParamType => m_FilterParamType;

        public override void OnAddedToScene()
        {
            m_Scrollbar ??= GetComponent<Scrollbar>();
        }

        public override void OnEnable()
        {
            if (m_Scrollbar == null) return;
            m_Scrollbar.OnValueChanged += OnValueChanged;
        }

        public override void OnDisable()
        {
            if (m_Scrollbar == null) return;
            m_Scrollbar.OnValueChanged -= OnValueChanged;
        }

        private void OnValueChanged(float value)
        {
            try
            {
                m_UIEvent?.Invoke(value);
            }
            catch (Exception e)
            {
                Logger.LogError(e);
                throw;
            }
        }
    }
}