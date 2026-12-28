using System;
using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    [InfoBox("提示: 可用事件参数 <参数1:bool(当前状态)>")]
    [LabelText("开关<bool>")]
    [RequireComponent(typeof(Toggle))]
    [AddComponentMenu("YIUIBind/Event/开关 【Toggle】 UIEventBindToggle")]
    public class UIEventBindToggle : UIEventBind
    {
        [SerializeField]
        [ReadOnly]
        [Required("必须有此组件")]
        [LabelText("下拉菜单")]
        private Toggle m_Toggle;

        protected override bool IsTaskEvent => false;

        [NonSerialized]
        private readonly List<EUIEventParamType> m_FilterParamType = new()
        {
            EUIEventParamType.Bool
        };

        protected override List<EUIEventParamType> GetFilterParamType => m_FilterParamType;

        public override void OnAddedToScene()
        {
            m_Toggle ??= GetComponent<Toggle>();
        }

        public override void OnEnable()
        {
            if (m_Toggle == null) return;
            m_Toggle.OnValueChanged += OnValueChanged;
        }

        public override void OnDisable()
        {
            if (m_Toggle == null) return;
            m_Toggle.OnValueChanged -= OnValueChanged;
        }

        private void OnValueChanged(bool value)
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