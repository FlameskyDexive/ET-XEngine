namespace ET
{
    public class BTTargetInFrontOfCaster : BTCondition
    {
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Caster;
        
        [XEngine.Runtime.BoxGroup("输入参数")]
        [BTInput(typeof(Unit))]
        public string Target;
        
        public int SpellConfigId;
    }
}