namespace ET
{
    public class BTHasThreat: BTCondition
    {
        [BTInput(typeof(Unit))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Unit;
    }
}
