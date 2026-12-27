namespace ET
{
    public class BTCreateBuffUnit: BTAction
    {
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Caster;
        
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Target;
        
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Buff))]
        public string Buff;
        
        [XEngine.Runtime.BoxGroup("输出参数")]
        [BTInput(typeof(Unit))]
        public string Unit;
        
        public int UnitConfigId;
    }
}