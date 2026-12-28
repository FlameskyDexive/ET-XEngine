using System;
using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime;

namespace YIUIFramework
{
    [InfoBox("提示: 可用事件参数 <参数1:XENGINE.GameObj(被控制的对象),bool(激活状态)>")]
    [LabelText("显隐<XENGINE.GameObj,bool>")]
    [AddComponentMenu("YIUIBind/Event/显隐 【Active】 UIEventBindActive")]
    public class UIEventBindActive : UIEventBind
    {
        protected override bool IsTaskEvent => false;

        [NonSerialized]
        private readonly List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType>
                                                                     {
                                                                         EUIEventParamType.UnityGameObject,
                                                                         EUIEventParamType.Bool,
                                                                     };

        protected override List<EUIEventParamType> GetFilterParamType => m_FilterParamType;

        public override void OnEnable()
        {
            try
            {
                m_UIEvent?.Invoke(GameObject, true);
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
                m_UIEvent?.Invoke(GameObject, false);
            }
            catch (Exception e)
            {
                Logger.LogError(e);
                throw;
            }
        }
    }
}
