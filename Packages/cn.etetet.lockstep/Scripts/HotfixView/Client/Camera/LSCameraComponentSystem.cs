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
                    if (cam != null && cam.EnabledInHierarchy && go.Name != "YIUICamera")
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
                // Keep MainCamera at Depth 0 so ScreenSpaceOverlay YIUI / LockStep HUD renders cleanly on top.
                self.Camera.Depth = 0;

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
                self.Transform.Rotation = Quaternion.FromEuler(25f, 0f, 0f);
            }
        }

        public static void SwitchTarget(this LSCameraComponent self)
        {
            Room room = self.GetParent<Room>();
            if (room == null || room.PlayerIds.Count == 0)
            {
                return;
            }

            self.index = (self.index + 1) % room.PlayerIds.Count;
            self.MyUnitView = null;
        }

        [EntitySystem]
        private static void LateUpdate(this LSCameraComponent self)
        {
            // 摄像机每帧更新位置
            Room room = self.GetParent<Room>();
            if (room == null || room.PlayerIds.Count == 0)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Tab))
            {
                self.SwitchTarget();
            }

            LSUnitView lsUnit = self.MyUnitView;
            if (lsUnit == null)
            {
                long id;
                if (room.IsReplay || self.index > 0)
                {
                    id = room.PlayerIds[self.index % room.PlayerIds.Count];
                }
                else
                {
                    id = room.GetParent<Scene>().GetComponent<PlayerComponent>().MyId;
                    int myIdx = room.PlayerIds.IndexOf(id);
                    if (myIdx >= 0)
                    {
                        self.index = myIdx;
                    }
                }

                self.MyUnitView = room.GetComponent<LSUnitViewComponent>()?.GetChild<LSUnitView>(id);
                lsUnit = self.MyUnitView;
            }

            if (lsUnit == null || self.Transform == null || lsUnit.Transform == null || !lsUnit.Transform.GameObject.IsValid())
            {
                return;
            }

            Float3 pos = lsUnit.Transform.Position;
            self.Transform.Position = new Float3(pos.X, pos.Y + 6.5f, pos.Z - 11.5f);
            self.Transform.LookAt(new Float3(pos.X, pos.Y + 1.4f, pos.Z));
        }
    }
}
