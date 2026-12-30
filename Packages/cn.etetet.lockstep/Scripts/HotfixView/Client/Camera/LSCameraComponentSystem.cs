using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSCameraComponent))]
    [FriendOf(typeof(LSCameraComponent))]
    public static partial class LSCameraComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSCameraComponent self)
        {
            var scene = XEngine.Runtime.Resources.Scene.Current;
            if (scene != null)
            {
                foreach (var go in scene.AllObjects)
                {
                    if (go == null)
                    {
                        continue;
                    }

                    Camera cam = go.GetComponent<Camera>();
                    if (cam != null && cam.EnabledInHierarchy)
                    {
                        self.Camera = cam;
                        if (go.Name == "MainCamera" || go.Name == "Main Camera")
                        {
                            break;
                        }
                    }
                }
            }

            if (self.Camera != null)
            {
                if (self.Camera.Depth < 10)
                {
                    self.Camera.Depth = 10;
                }

                foreach (var mb in self.Camera.GameObject.GetComponents<MonoBehaviour>())
                {
                    if (mb != null && mb.GetType().Name == "CameraRigBrain")
                    {
                        mb.Enabled = false;
                    }
                }
            }

            if (self.Transform != null)
            {
                self.Transform.Rotation = Quaternion.FromEuler(20f, 0f, 0f);
            }
        }

        [EntitySystem]
        private static void LateUpdate(this LSCameraComponent self)
        {
            // 摄像机每帧更新位置
            Room room = self.GetParent<Room>();
            if (room.IsReplay)
            {
                if (Input.GetKeyDown(KeyCode.Tab))
                {
                    ++self.index;
                    self.MyUnitView = null;
                }
            }

            LSUnitView lsUnit = self.MyUnitView;
            if (lsUnit == null)
            {
                long id = room.IsReplay ? room.PlayerIds[self.index % room.PlayerIds.Count] : room.GetParent<Scene>().GetComponent<PlayerComponent>().MyId;
                self.MyUnitView = room.GetComponent<LSUnitViewComponent>().GetChild<LSUnitView>(id);
                lsUnit = self.MyUnitView;
            }

            if (lsUnit == null || self.Transform == null || lsUnit.Transform == null)
            {
                return;
            }

            Float3 pos = lsUnit.Transform.Position;
            self.Transform.Position = new Float3(pos.X, pos.Y + 3f, pos.Z - 5f);
            self.Transform.LookAt(new Float3(pos.X, pos.Y + 1f, pos.Z));
        }
    }
}
