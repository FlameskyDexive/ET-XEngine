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

        [EntitySystem]
        private static void Destroy(this LSUnitView self)
        {
            if (self.GameObject != null && self.GameObject.IsValid())
            {
                EngineObject.Destroy(self.GameObject);
            }

            self.GameObject = null;
            self.Transform = null;
        }

        [LSEntitySystem]
        private static void LSRollback(this LSUnitView self)
        {
            self.Unit = default;
            LSUnit unit = self.GetUnit();
            if (unit == null || self.Transform == null || !self.Transform.GameObject.IsValid())
            {
                return;
            }

            self.Position = unit.Position.ToVector();
            self.Rotation = unit.Rotation.ToQuaternion();
            self.totalTime = 0f;
            self.t = 0f;
            self.Transform.Position = LSViewTerrainHelper.WithGroundY(self.Position);
            self.Transform.Rotation = self.Rotation;
        }

        [EntitySystem]
        private static void Update(this LSUnitView self)
        {
            LSUnit unit = self.GetUnit();
            if (unit == null || self.Transform == null || !self.Transform.GameObject.IsValid())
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
                self.GetComponent<LSAnimatorComponent>()?.SetFloatValue("Speed", speed2);
            }
            else
            {
                self.GetComponent<LSAnimatorComponent>()?.SetFloatValue("Speed", 0f);
            }

            self.t += Time.DeltaTime;
            float rotT = Maths.Clamp(self.t * 8f, 0f, 1f);
            self.Transform.Rotation = Quaternion.Slerp(self.Transform.Rotation, self.Rotation, rotT);

            Float3 targetVisualPos = LSViewTerrainHelper.WithGroundY(self.Position);
            if (self.totalTime > 1e-5f)
            {
                float posT = Maths.Clamp(self.t / self.totalTime, 0f, 1f);
                Float3 curPos = self.Transform.Position;
                Float3 interp = curPos + (targetVisualPos - curPos) * posT;
                self.Transform.Position = LSViewTerrainHelper.WithGroundY(interp);
            }
            else
            {
                self.Transform.Position = targetVisualPos;
            }
        }

        private static LSUnit GetUnit(this LSUnitView self)
        {
            LSUnit unit = self.Unit;
            if (unit != null)
            {
                return unit;
            }

            Room room = self.IScene as Room;
            if (room?.LSWorld == null)
            {
                return null;
            }

            self.Unit = room.LSWorld.GetComponent<LSUnitComponent>()?.GetChild<LSUnit>(self.Id);
            return self.Unit;
        }
    }
}
