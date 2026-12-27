namespace ET
{
    [System.Serializable]
    public class TargetSelectorSingle : TargetSelector
    {
        [XEngine.Runtime.BoxGroup("输出参数")]
        [BTOutput(typeof(Unit))]
        public string Unit = "Unit";
        
        public UnitType UnitType;
    }
}