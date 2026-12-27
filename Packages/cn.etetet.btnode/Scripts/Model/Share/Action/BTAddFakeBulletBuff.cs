namespace ET
{
    [System.Serializable]
    public class BTAddFakeBulletBuff: BTAction
    {
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Caster;
        
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Target;
        
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Buff))]
        public string Buff;
        
        [XEngine.Runtime.BoxGroup("输出参数")]
        [BTInput(typeof(Buff))]
        public string OutputBuff;

        public int ConfigId;

        public int Speed;
    }
}