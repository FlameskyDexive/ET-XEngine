using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    [ChildOf(typeof(LSUnitViewComponent))]
    public class LSUnitView : Entity, IAwake<GameObject>, IUpdate, IDestroy, ILSRollback
    {
        public GameObject GameObject { get; set; }
        public Transform Transform { get; set; }
        public EntityRef<LSUnit> Unit;
        public Float3 Position;
        public Quaternion Rotation;
        public float totalTime;
        public float t;
    }
}
