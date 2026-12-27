using MongoDB.Bson.Serialization.Attributes;
using XEngine.Vector;
using XEngine.Runtime;

namespace ET
{
    public class BTCreateEffectOnPos : BTNode
    {
        [BTInput(typeof(Float3))]
        public string Pos;
        
#if UNITY
        [LabelText("特效资源名")]
#endif
        public string EffectName;

        public int Duration = 5000;
    }
}
