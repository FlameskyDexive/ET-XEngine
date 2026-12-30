using System;
using TrueSync;
using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSUnitView))]
    [LSEntitySystemOf(typeof(LSUnitView))]
    [FriendOf(typeof(LSUnitView))]
    public static partial class LSUnitViewSystem
    {
        [EntitySystem]
        private static void Awake(this LSUnitView self, GameObject go)
        {
            self.GameObject = go;
            self.Transform = go?.Transform;
        }

        [LSEntitySystem]
        private static void LSRollback(this LSUnitView self)
        {
        }

        [EntitySystem]
        private static void Update(this LSUnitView self)
        {
            LSUnit unit = self.GetUnit();
            if (unit == null || self.Transform == null)
            {
                return;
            }

            Float3 unitPos = unit.Position.ToVector();
            const float speed = 6f;
            float speed2 = speed;

            if (unitPos != self.Position)
            {
                float distance = Float3.Length(unitPos - self.Position);
                self.totalTime = distance / speed2;
                self.t = 0f;
                self.Position = unitPos;
                self.Rotation = unit.Rotation.ToQuaternion();
            }

            LSInput input = unit.GetComponent<LSInputComponent>().LSInput;
            if (input.V != TSVector2.zero)
            {
                self.GetComponent<LSAnimatorComponent>().SetFloatValue("Speed", speed2);
            }
            else
            {
                self.GetComponent<LSAnimatorComponent>().SetFloatValue("Speed", 0f);
            }

            self.t += Time.DeltaTime;
            float rotT = Maths.Clamp(self.t, 0f, 1f);
            self.Transform.Rotation = Quaternion.Slerp(self.Transform.Rotation, self.Rotation, rotT);
            if (self.totalTime > 1e-5f)
            {
                float posT = Maths.Clamp(self.t / self.totalTime, 0f, 1f);
                Float3 curPos = self.Transform.Position;
                self.Transform.Position = curPos + (self.Position - curPos) * posT;
            }
            else
            {
                self.Transform.Position = self.Position;
            }
        }

        private static LSUnit GetUnit(this LSUnitView self)
        {
            LSUnit unit = self.Unit;
            if (unit != null)
            {
                return unit;
            }

            self.Unit = (self.IScene as Room).LSWorld.GetComponent<LSUnitComponent>().GetChild<LSUnit>(self.Id);
            return self.Unit;
        }
    }
}
