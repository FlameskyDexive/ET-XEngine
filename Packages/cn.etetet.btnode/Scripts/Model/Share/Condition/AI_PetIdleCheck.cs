namespace ET
{
    public class AI_PetIdleCheck: BTCondition
    {
        [BTInput(typeof(Buff))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Buff;
    }
}
