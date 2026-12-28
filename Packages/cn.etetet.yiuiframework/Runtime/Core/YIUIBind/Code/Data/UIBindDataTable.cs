//------------------------------------------------------------
// Author: 亦亦
// Mail: 379338943@qq.com
// Data: 2023年2月12日
//------------------------------------------------------------

using System;
using System.Collections.Generic;
using ET;
using XEngine.Runtime;

using XEngine.Runtime;

namespace YIUIFramework
{
    //[DetailedInfoBox("UI 数据表 点击展开详细介绍", @"李胜扬")]
    //[AddComponentMenu("YIUIBind/★★★YIUI Data Table 数据表★★★")]
    [HideLabel]
    [Serializable]
    [HideMonoScript]
    [DisallowMultipleComponent]
    [AddComponentMenu("")]
    public sealed partial class UIBindDataTable : MonoBehaviour
    {
        [OdinSerialize]
        [HideLabel]
        [ShowInInspector]
        [Title("所有数据", TitleAlignment = TitleAlignments.Centered)]
        [OnStateUpdate("@$property.State.Expanded = true")]
        [DictionaryDrawerSettings(KeyLabel = "数据名称", ValueLabel = "数据内容", IsReadOnly = true, DisplayMode = DictionaryDisplayOptions.ExpandedFoldout)]
        private Dictionary<string, UIData> m_DataDic = new Dictionary<string, UIData>();

        public IReadOnlyDictionary<string, UIData> DataDic => m_DataDic;

        public override void OnAddedToScene()
        {
            InitDataTable();
        }

        public UIData FindData(string dataName)
        {
            if (string.IsNullOrEmpty(dataName)) return null;

            return this.m_DataDic.GetValueOrDefault(dataName);
        }

        public T FindDataValue<T>(string dataName) where T : UIDataValue
        {
            var uiData = FindData(dataName);
            if (uiData == null)
            {
                Logger.LogErrorContext(this, $"{GameObject.Name} 未找到这个数据请检查 {dataName}");
                return default;
            }

            if (uiData.DataValue == null)
            {
                Logger.LogErrorContext(this, $"{GameObject.Name} 数据没有初始化没有值 {dataName}");
                return default;
            }

            return (T)uiData.DataValue;
        }

        #region 递归初始化所有绑定数据

        private void InitDataTable()
        {
            InitializeBinds(Transform);
        }

        private void InitializeBinds(Transform transform)
        {
            #if YIUIMACRO_BIND_INITIALIZE
            Logger.LogErrorContext(transform,$"{transform.GameObject.Name} 初始化调用所有子类 UIDataBind 绑定");
            #endif
            foreach (var bind in transform.GameObject.GetComponents<UIDataBind>())
            {
                bind.Initialize(true);
            }

            foreach (Transform child in transform.GetChildren())
            {
                InitializeBindsDeep(child);
            }
        }

        private void InitializeBindsDeep(Transform transform)
        {
            if (transform.GameObject.HasComponent<UIBindDataTable>())
            {
                return;
            }

            foreach (var bind in transform.GameObject.GetComponents<UIDataBind>())
            {
                bind.Initialize(true);
            }

            foreach (Transform child in transform.GetChildren())
            {
                InitializeBindsDeep(child);
            }
        }

        #endregion
    }
}