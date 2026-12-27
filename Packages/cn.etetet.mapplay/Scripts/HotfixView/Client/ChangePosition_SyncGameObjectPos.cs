using XEngine.Runtime;
using XEngine.Runtime;

namespace ET.Client
{
    [Event(SceneType.Current)]
    public class ChangePosition_SyncGameObjectPos: AEvent<Scene, ChangePosition>
    {
        protected override async ETTask Run(Scene scene, ChangePosition args)
        {
            Unit unit = args.Unit;
            GameObjectComponent gameObjectComponent = unit.GetComponent<GameObjectComponent>();
            if (gameObjectComponent == null)
            {
                return;
            }

            Transform transform = gameObjectComponent.Transform;

            transform.Position = unit.Position;
            transform.Rotation = unit.Rotation;
            
            // 贴地
            GameObjectPosHelper.OnTerrain(transform);

            // 摄像机跟随
            CinemachineComponent cinemachineComponent = unit.GetComponent<CinemachineComponent>();
            if (cinemachineComponent != null)
            {
                cinemachineComponent.Follow.Position = cinemachineComponent.Head.Position;
            }
            
            await ETTask.CompletedTask;
        }
    }
}