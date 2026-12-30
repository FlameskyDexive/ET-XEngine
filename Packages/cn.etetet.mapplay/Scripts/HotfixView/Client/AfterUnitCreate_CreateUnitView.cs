using XEngine.Vector;
using XEngine.Runtime;

namespace ET.Client
{
    [Event(SceneType.Current)]
    public class AfterUnitCreate_CreateUnitView: AEvent<Scene, AfterUnitCreate>
    {
        protected override async ETTask Run(Scene scene, AfterUnitCreate args)
        {
            EntityRef<Scene> sceneRef = scene;
            Unit unit = args.Unit;
            EntityRef<Unit> unitRef = unit;
            // Unit View层
            string assetsName = $"Packages/cn.etetet.map/Bundles/Units/{unit.Config().Name}.prefab";
            GameObject bundleGameObject = await scene.GetComponent<ResourcesLoaderComponent>().LoadAssetAsync<GameObject>(assetsName);

            scene = sceneRef;
            unit = unitRef;
            if (scene == null || unit == null)
            {
                if (bundleGameObject != null)
                {
                    XEngine.Runtime.EngineObject.Destroy(bundleGameObject);
                }
                return;
            }

            GlobalComponent globalComponent = scene.Root().GetComponent<GlobalComponent>();
            GameObject go = bundleGameObject;
            if (go != null && globalComponent.Unit != null) go.Transform.SetParent(globalComponent.Unit, true);
            go.AddComponent<GameObjectEntityRef>().Entity = unit;
            go.Transform.Position = unit.Position;
            go.Transform.Rotation = unit.Rotation;

            {
                using var _ = await scene.Root().CoroutineLockComponent.Wait(CoroutineLockType.SceneChange, 0);
                scene = sceneRef;
                unit = unitRef;
                if (scene == null || unit == null)
                {
                    if (go != null)
                    {
                        XEngine.Runtime.EngineObject.Destroy(go);
                    }
                    return;
                }
                GameObjectPosHelper.OnTerrain(go.Transform);
            }

            unit.AddComponent<GameObjectComponent>().GameObject = go;
            unit.AddComponent<AnimatorComponent>();
            
            if (scene.Root().GetComponent<PlayerComponent>().MyId == unit.Id)
            {
                unit.AddComponent<CinemachineComponent>();
                unit.AddComponent<InputSystemComponent>();
                unit.AddComponent<SpellIndicatorComponent>();
            }
            else
            {
                //临时做法 //不是玩家的Unit，添加一个血条显示
                //await YIUIFactory.InstantiateAsync<HPView3DComponent>(unit, go.Transform);
                await YIUIFactory.InstantiateAsync<HPViewComponent>(scene, unit, scene.YIUIMgr().UICache.Transform);
            }
            
            await ETTask.CompletedTask;
        }
    }
}