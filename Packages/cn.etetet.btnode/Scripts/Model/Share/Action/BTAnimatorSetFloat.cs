namespace ET
{
    public class BTAnimatorSetFloat: BTAction
    {
        [BTInput(typeof(Unit))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Unit;
        
        public MotionType MotionType;
        public float Value;
    }
}