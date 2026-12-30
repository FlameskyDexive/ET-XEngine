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
    //[DetailedInfoBox("UI 事件表 点击展开详细介绍", @"李胜扬")]
    //[AddComponentMenu("YIUIBind/★★★YIUI Event Table 事件表★★★")]
    [HideLabel]
    [Serializable]
    [HideMonoScript]
    [DisallowMultipleComponent]
    [AddComponentMenu("")]
    public sealed partial class UIBindEventTable : MonoBehaviour
    {
        [OdinSerialize]
        [ShowInInspector]
        [HideLabel]
        [Searchable]
        [Title("所有事件", TitleAlignment = TitleAlignments.Centered)]
        [OnStateUpdate("@$property.State.Expanded = true")]
        [DictionaryDrawerSettings(KeyLabel = "事件名称", ValueLabel = "事件内容", IsReadOnly = true, DisplayMode = DictionaryDisplayOptions.ExpandedFoldout)]
        [Delayed]
        private Dictionary<string, UIEventBase> m_EventDic = new Dictionary<string, UIEventBase>();

        public IReadOnlyDictionary<string, UIEventBase> EventDic => m_EventDic;

        public override void OnAddedToScene()
        {
            InitEventTable();
        }

        public UIEventBase FindEvent(string eventName)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Logger.LogError($"空的事件名称  请检查");
                return null;
            }

            return m_EventDic.TryGetValue(eventName, out var value) ? value : null;
        }

        public T FindEvent<T>(string eventName) where T : UIEventBase
        {
            var ev = FindEvent(eventName);
            if (ev == null && !string.IsNullOrEmpty(eventName) && m_EventDic.ContainsKey(eventName))
            {
                // Fallback for closed-generic UIEventP1<T>/UITaskEventP1<T> entries whose $type wasn't resolved by Echo.
                ev = Activator.CreateInstance(typeof(T)) as UIEventBase;
                if (ev != null)
                {
                    ev.SetName(eventName);
                    m_EventDic[eventName] = ev;
                }
            }
            return (T)ev;
        }

        /// <summary>
        /// 清除指定事件
        /// </summary>
        public bool ClearEvent(string eventName)
        {
            if (!m_EventDic.TryGetValue(eventName, out var uiEvent))
            {
                Logger.LogError($"没有这个事件定义{eventName}");
                return false;
            }

            return uiEvent.Clear();
        }

        /// <summary>
        /// 清除所有事件
        /// 危险!! 运行时没这个需求
        /// </summary>
        public void ClearAllEvents()
        {
            foreach (var uiEvent in m_EventDic.Values)
            {
                uiEvent.Clear();
            }

            m_EventDic.Clear();
        }

        public override void OnDispose()
        {
            ClearAllEvents();
            base.OnDispose();
        }

        #region 递归初始化所有绑定数据

        private void InitEventTable()
        {
            InitializeBinds(Transform);
        }

        private void InitializeBinds(Transform transform)
        {
            #if YIUIMACRO_BIND_INITIALIZE
            Logger.LogErrorContext(transform,$"{transform.GameObject.Name} 初始化调用所有子类 UIEventBind 绑定");
            #endif

            foreach (var bind in transform.GameObject.GetComponents<UIEventBind>())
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
            if (transform.GameObject.HasComponent<UIBindEventTable>())
            {
                return;
            }

            foreach (var bind in transform.GameObject.GetComponents<UIEventBind>())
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