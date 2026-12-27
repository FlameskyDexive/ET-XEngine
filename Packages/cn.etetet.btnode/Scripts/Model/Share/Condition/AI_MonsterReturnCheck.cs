namespace ET
{
    public class AI_MonsterReturnCheck: BTCondition
    {
        [BTInput(typeof(Buff))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Buff;
    }
}
