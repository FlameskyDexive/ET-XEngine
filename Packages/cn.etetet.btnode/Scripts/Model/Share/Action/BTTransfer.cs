namespace ET
{
    public class BTTransfer: BTAction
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
        
        public int TransferId;
    }
}