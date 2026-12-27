namespace ET
{
    public class BTPhaseAdd: BTAction
    {
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Unit;
        
        public PhaseType phaseType;
    }
}