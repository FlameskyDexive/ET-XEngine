using System;
using XEngine.Runtime;
using XEngine.Runtime;

namespace YIUIFramework
{
    /// <summary>
    /// 数据选择数据展示
    /// </summary>
    [Serializable]
    [HideLabel]
    [HideReferenceObjectPicker]
    public class UIDataSelect
    {
        [SerializeField]
        [LabelText("名称")]
        [ReadOnly]
        private string m_DataName;

        [SerializeField]
        [ShowInInspector]
        [LabelText("类型")]
        [ReadOnly]
        private EUIBindDataType m_DataType;

        #if XENGINE_EDITOR
        [ShowInInspector]
        [LabelText("值")]
        [ReadOnly]
        private string m_DataValue
        {
            get
            {
                return m_Data?.GetValueToString();
            }
        }
        #endif

        [SerializeField]
        [HideInInspector]
        private UIData m_Data;

        public UIData Data => m_Data;

        public UIDataSelect()
        {
        }

        public UIDataSelect(UIData uiData)
        {
            RefreshData(uiData);
        }

        public void RefreshData(UIData uiData)
        {
            m_Data     = uiData;
            m_DataName = m_Data.Name;
            m_DataType = m_Data.DataValue.UIBindDataType;
        }

        public void ChangeName(string name)
        {
            m_DataName = name;
        }
    }
}
