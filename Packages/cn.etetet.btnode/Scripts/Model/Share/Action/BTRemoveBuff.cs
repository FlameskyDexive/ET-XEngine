namespace ET
{
    public class BTRemoveBuff: BTAction
    {
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Unit;
        
        public int ConfigId;

        public BuffFlags RemoveType;
    }
}