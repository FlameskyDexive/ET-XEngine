namespace ET
{
    public class BTTameBeast : BTAction
    {
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Unit;
        
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Target;
        
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Buff))]
        public string Buff;

        public int AIConfigId;
    }
}