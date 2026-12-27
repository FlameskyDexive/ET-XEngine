using System.Collections.Generic;
using XEngine.Vector;

namespace ET
{
    public class BTGetUnitTargetPos: BTAction
    {
        [BTInput(typeof(Unit))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Unit;

        [BTOutput(typeof(Float3))]
        [XEngine.Runtime.BoxGroup("输出参数")]
        public string Pos;
    }
}