using XEngine.Runtime;

namespace ET
{
    public class BTAnimatorSetBool: BTAction
    {
        [BTInput(typeof(Unit))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Unit;
        [LabelWidth(80)]
        public MotionType MotionType;
        public bool Value;
    }
}