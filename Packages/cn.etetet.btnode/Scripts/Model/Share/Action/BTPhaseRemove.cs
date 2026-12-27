namespace ET
{
    public class BTPhaseRemove: BTAction
    {
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Unit;
        
        public PhaseType phaseType;
    }
}