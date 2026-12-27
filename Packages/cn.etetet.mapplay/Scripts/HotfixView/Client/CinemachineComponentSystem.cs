using XEngine.CameraRig;
using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    [EntitySystemOf(typeof(CinemachineComponent))]
    public static partial class CinemachineComponentSystem
    {
        [EntitySystem]
        private static void Awake(this CinemachineComponent self)
        {
            GameObjectComponent gameObjectComponent = self.GetParent<Unit>().GetComponent<GameObjectComponent>();

            GameObject virtualCamera = SceneFindHelper.Find("/Global/Virtual Camera");
            CameraRigVirtualCamera vcam = virtualCamera?.GetComponent<CameraRigVirtualCamera>();
            self.VirtualCamera = vcam;

            var bp = gameObjectComponent.GameObject?.GetComponent<BindPointComponent>()?.GetBindPoints();
            if (bp != null && bp.TryGetValue(BindPoint.Head, out Transform headbone))
            {
                self.Head = headbone;
            }

            self.Follow = new GameObject("CameraFollow").Transform;
            Transform followTransform = self.Follow;
            var unitRoot = SceneFindHelper.Find("Global/Unit");
            if (unitRoot != null) followTransform.SetParent(unitRoot.Transform, true);
            if (self.Head != null) followTransform.Position = self.Head.Position;
            if (gameObjectComponent.GameObject != null) followTransform.Rotation = gameObjectComponent.GameObject.Transform.Rotation;

            if (vcam != null)
            {
                vcam.LookAt = followTransform.GameObject;
                vcam.Follow = followTransform.GameObject;
            }
        }

        public static void RotationFollow(this CinemachineComponent self, Float2 v)
        {
            if (self.Follow == null) return;
            Float3 eulerAngles = self.Follow.LocalEulerAngles;
            v /= 5f;
            eulerAngles.X += v.Y;
            if (eulerAngles.X >= 360f) eulerAngles.X -= 360f;
            if (eulerAngles.X < 0f) eulerAngles.X += 360f;

            eulerAngles.Y += v.X;
            if (eulerAngles.Y >= 360f) eulerAngles.Y -= 360f;
            if (eulerAngles.Y < 0f) eulerAngles.Y += 360f;

            if (eulerAngles.X < 10f) eulerAngles.X = 10f;
            if (eulerAngles.X > 80f) eulerAngles.X = 80f;
            self.Follow.Rotation = Quaternion.FromEuler(eulerAngles);
        }
    }
}
