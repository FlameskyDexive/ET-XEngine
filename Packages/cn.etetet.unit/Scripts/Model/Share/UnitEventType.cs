using XEngine.Vector;

namespace ET
{
    public struct ChangePosition
    {
        public EntityRef<Unit> Unit;
        public Float3 OldPos;
    }

    public struct ChangeRotation
    {
        public EntityRef<Unit> Unit;
    }
}