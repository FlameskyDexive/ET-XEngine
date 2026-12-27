namespace ET
{
    public class BTNumericChange : BTAction
    {
        [BTInput(typeof(Unit))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Unit;
        
        [BTInput(typeof(Buff))]
        [XEngine.Runtime.BoxGroup("输入参数")]
        public string Buff;
        
        [XEngine.Runtime.LabelText("数值类型")]
        public NumericType NumericType;
        
        [XEngine.Runtime.LabelText("数值")]
        public int Value;

    }
}
