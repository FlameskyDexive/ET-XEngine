using System.Collections.Generic;

namespace ET
{
    public class BTForeachUnit: BTDecorate
    {
        [BTInput(typeof(List<long>))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Units;
        
        [BTOutput(typeof(Unit))]
        [XEngine.Runtime.BoxGroup("输出参数")]
        public string Unit;
    }
}