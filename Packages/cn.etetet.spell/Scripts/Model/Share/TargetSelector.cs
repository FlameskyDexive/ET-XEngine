using System.Collections.Generic;
using XEngine.Vector;

namespace ET
{
    public abstract class TargetSelector : BTRoot
    {
        //[XEngine.Runtime.ReadOnly]
        [XEngine.Runtime.BoxGroup("输出参数")]
        [BTOutput(typeof(Buff))]
        public string Buff = "Buff";
        
        [XEngine.Runtime.BoxGroup("输出参数")]
        [BTOutput(typeof(Unit))]
        public string Caster = "Caster";
        
        [XEngine.Runtime.BoxGroup("输出参数")]
        [BTOutput(typeof(Unit))]
        public string Owner = "Owner";

        public int MaxDistance;

        public int MinDistance;
    }
    

    

    

    

    

}