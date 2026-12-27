using System.Collections.Generic;

namespace ET
{
    public class BTGetSpellTargetUnits: BTAction
    {
        [BTInput(typeof(Buff))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Buff;

        [BTOutput(typeof(List<long>))]
        [XEngine.Runtime.BoxGroup("输出参数")]
        public string Units;
    }
}