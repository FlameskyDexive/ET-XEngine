using System;
using System.Collections.Generic;
using ET;
using XEngine.Runtime;
using XEngine.Runtime;

namespace YIUIFramework
{
    [InfoBox("提示: 可用事件参数 <参数1:XENGINE.GameObj(被控制的对象),bool(激活状态)>")]
    [LabelText("显隐<XENGINE.GameObj,bool>")]
    [AddComponentMenu("YIUIBind/TaskEvent/显隐 【Active】 UITaskEventBindActive")]
    public class UITaskEventBindActive : UIEventBind
    {
        protected override bool IsTaskEvent => true;

        [NonSerialized]
        private readonly List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType>
                                                                     {
                                                                         EUIEventParamType.UnityGameObject, EUIEventParamType.Bool,
                                                                     };

        protected override List<EUIEventParamType> GetFilterParamType => m_FilterParamType;

        public override void OnEnable()
        {
            try
            {
                OnTaskEvent(true).Coroutine();
            }
            catch (Exception e)
            {
                Logger.LogError(e);
                throw;
            }
        }

        public override void OnDisable()
        {
            try
            {
                OnTaskEvent(false).Coroutine();
            }
            catch (Exception e)
            {
                Logger.LogError(e);
                throw;
            }
        }

        private async ETTask OnTaskEvent(bool value)
        {
            await m_UIEvent?.InvokeAsync(GameObject, value);
        }
    }
}
