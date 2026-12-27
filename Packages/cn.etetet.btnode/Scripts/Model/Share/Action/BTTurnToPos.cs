using XEngine.Vector;

namespace ET
{
    public class BTTurnToPos: BTAction
    {
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Caster;
        
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Float3))]
        public string Pos;
        
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Buff))]
        public string Buff;
    }
}