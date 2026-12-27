using XEngine.Runtime;

namespace ET
{
    //[LabelText("移除Buff效果 (客户端)")]
    //[HideReferenceObjectPicker]
    public class EffectClientBuffRemove: EffectNode
    {
        [BTOutput(typeof(Buff))]
        [ReadOnly]
        [BoxGroup("输出参数")]
        public string Buff = "Buff";
        
        [BTOutput(typeof(Unit))]
        //[XEngine.Runtime.ReadOnly]
        [XEngine.Runtime.BoxGroup("输出参数")]
        public string Unit = "Unit";
        
        [BTOutput(typeof(Unit))]
        //[XEngine.Runtime.ReadOnly]
        [XEngine.Runtime.BoxGroup("输出参数")]
        public string Caster = "Caster";
    }
}