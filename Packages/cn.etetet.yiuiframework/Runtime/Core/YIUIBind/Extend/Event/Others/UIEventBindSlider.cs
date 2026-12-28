using System;
using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    [InfoBox("提示: 可用事件参数 <参数1:float(当前滑动值)>")]
    [LabelText("滑动条<Float>")]
    [RequireComponent(typeof(Slider))]
    [AddComponentMenu("YIUIBind/Event/滑动条 【Slider】 UIEventBindSlider")]
    public class UIEventBindSlider : UIEventBind
    {
        [SerializeField]
        [ReadOnly]
        [Required("必须有此组件")]
        [LabelText("滑动条")]
        private Slider m_Slider;

        protected override bool IsTaskEvent => false;

        [NonSerialized]
        private readonly List<EUIEventParamType> m_FilterParamType = new()
        {
            EUIEventParamType.Float
        };

        protected override List<EUIEventParamType> GetFilterParamType => m_FilterParamType;

        public override void OnAddedToScene()
        {
            m_Slider ??= GetComponent<Slider>();
        }

        public override void OnEnable()
        {
            if (m_Slider == null) return;
            m_Slider.OnValueChanged += OnValueChanged;
        }

        public override void OnDisable()
        {
            if (m_Slider == null) return;
            m_Slider.OnValueChanged -= OnValueChanged;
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