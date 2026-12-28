#if TextMeshPro
using System;
using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime;
using TMPro;

namespace YIUIFramework
{
    [InfoBox("提示: 可用事件参数 <参数1:int(下拉菜单被选择的索引值)>")]
    [LabelText("下拉菜单<int>")]
    [RequireComponent(typeof(TMP_Dropdown))]
    [AddComponentMenu("YIUIBind/Event/下拉菜单 【Dropdown TMP】 UIEventBindDropdownTMP")]
    public class UIEventBindDropdownTMP : UIEventBind
    {
        [SerializeField]
        [ReadOnly]
        [Required("必须有此组件")]
        [LabelText("下拉菜单")]
        private TMP_Dropdown m_Dropdown;

        protected override bool IsTaskEvent => false;

        [NonSerialized]
        private readonly List<EUIEventParamType> m_FilterParamType = new()
        {
            EUIEventParamType.Int
        };

        protected override List<EUIEventParamType> GetFilterParamType => m_FilterParamType;

        public override void OnAddedToScene()
        {
            m_Dropdown ??= GetComponent<TMP_Dropdown>();
        }

        public override void OnEnable()
        {
            if (m_Dropdown == null) return;
            m_Dropdown.OnValueChanged += OnValueChanged;
        }

        public override void OnDisable()
        {
            if (m_Dropdown == null) return;
            m_Dropdown.OnValueChanged -= OnValueChanged;
        }

        private void OnValueChanged(int value)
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
#endif