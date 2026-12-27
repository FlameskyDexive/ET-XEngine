namespace ET
{
    public class BTCreatePet: BTAction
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
        public string Pet;
        
        public int UnitConfigId;
    }
}