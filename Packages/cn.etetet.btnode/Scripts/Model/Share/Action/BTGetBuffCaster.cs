using System.Collections.Generic;

namespace ET
{
    public class BTGetBuffCaster: BTAction
    {
        [BTInput(typeof(Buff))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Buff;

        [BTOutput(typeof(Unit))]
        [XEngine.Runtime.BoxGroup("输出参数")]
        public string Unit;
    }
}