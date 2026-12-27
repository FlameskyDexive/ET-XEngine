using XEngine.Runtime;

namespace ET
{
    //[LabelText("Buff被攻击时触发 (客户端)")]
    //[HideReferenceObjectPicker]
    public class EffectClientBuffHitted: EffectNode
    {
        [BTOutput(typeof(Buff))]
        //[XEngine.Runtime.ReadOnly]
        [XEngine.Runtime.BoxGroup("输出参数")]
        public string Buff = "Buff";
        
        [BTOutput(typeof(Unit))]
        //[XEngine.Runtime.ReadOnly]
        [XEngine.Runtime.BoxGroup("输出参数")]
        public string Unit = "Unit";
        
        [BTOutput(typeof(Unit))]
        //[XEngine.Runtime.ReadOnly]
        [XEngine.Runtime.BoxGroup("输出参数")]
        public string Caster = "Caster";
        
        // 攻击者
        [BTOutput(typeof(Buff))]
        //[XEngine.Runtime.ReadOnly]
        [XEngine.Runtime.BoxGroup("输出参数")]
        public string Attacker = "Attacker";
    }
}