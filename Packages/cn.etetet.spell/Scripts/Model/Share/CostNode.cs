namespace ET
{
    public class CostNode: BTRoot
    {
        [XEngine.Runtime.BoxGroup("输出参数")]
        [BTOutput(typeof(Buff))]
        public string Buff = "Buff";
        
        [XEngine.Runtime.BoxGroup("输出参数")]
        [BTOutput(typeof(Unit))]
        public string Unit = "Unit";

        [XEngine.Runtime.BoxGroup("输出参数")]
        [BTOutput(typeof(bool))]
        public string Check = "Check";
    }
}