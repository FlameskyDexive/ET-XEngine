namespace ET
{
    public class BTBuffRemoveTypeCase: BTCondition
    {
        [BTInput(typeof(Buff))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Buff;
        
        public BuffFlags BuffRemoveType;
    }
}