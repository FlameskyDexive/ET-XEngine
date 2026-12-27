using MongoDB.Bson.Serialization.Attributes;
using XEngine.Runtime;

namespace ET
{
    [System.Serializable]
    public class TargetSelectorPosition : TargetSelector
    {
        [XEngine.Runtime.BoxGroup("输出参数")]
        [BTOutput(typeof(Unit))]
        public string Pos = "Pos";

        public int Radius;

#if UNITY
        [LabelText("技能指示器资源名")]
#endif
        public string SpellIndicatorName;
    }
}
