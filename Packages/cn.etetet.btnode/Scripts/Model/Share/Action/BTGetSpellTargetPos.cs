using System.Collections.Generic;
using XEngine.Vector;

namespace ET
{
    public class BTGetSpellTargetPos: BTAction
    {
        [BTInput(typeof(Buff))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Buff;

        [BTOutput(typeof(Float3))]
        [XEngine.Runtime.BoxGroup("输出参数")]
        public string Pos;
    }
}