namespace ET
{
    public class BTBuffAddExpireTime: BTAction
    {
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Buff))]
        public string Buff;
        
        public int Value;

        public int Pct;
    }
}