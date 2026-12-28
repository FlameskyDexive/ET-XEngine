using System;
using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    [InfoBox("提示: 可用事件参数 <参数1:string(输入的值)>")]
    [LabelText("输入栏<string> 变化时")]
    [RequireComponent(typeof(InputField))]
    [AddComponentMenu("YIUIBind/Event/输入栏 【InputField】 UIEventBindInputField")]
    public class UIEventBindInputField : UIEventBind
    {
        [SerializeField]
        [ReadOnly]
        [Required("必须有此组件")]
        [LabelText("输入栏")]
        private InputField m_InputField;

        protected override bool IsTaskEvent => false;

        [NonSerialized]
        private readonly List<EUIEventParamType> m_FilterParamType = new()
        {
            EUIEventParamType.String
        };

        protected override List<EUIEventParamType> GetFilterParamType => m_FilterParamType;

        public override void OnAddedToScene()
        {
            m_InputField ??= GetComponent<InputField>();
        }

        public override void OnEnable()
        {
            if (m_InputField == null) return;
            m_InputField.OnValueChanged += OnValueChanged;
        }

        public override void OnDisable()
        {
            if (m_InputField == null) return;
            m_InputField.OnValueChanged -= OnValueChanged;
        }

        private void OnValueChanged(string value)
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