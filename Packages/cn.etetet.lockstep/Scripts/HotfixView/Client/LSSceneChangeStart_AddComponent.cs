using XEngine.Runtime.Resources;
using XEngine.Terrain;

namespace ET.Client
{
    [Event(SceneType.LockStep)]
    public class LSSceneChangeStart_AddComponent : AEvent<Scene, LSSceneChangeStart>
    {
        private const string Map1SceneLocation = "Packages/cn.etetet.map/Bundles/Scenes/Map1.scene";

        protected override async ETTask Run(Scene clientScene, LSSceneChangeStart args)
        {
            EntityRef<Scene> clientSceneRef = clientScene;
            Room room = clientScene.GetComponent<Room>();
            if (clientScene.Name != null && clientScene.Name.StartsWith("LSBot"))
            {
                return;
            }

            EntityRef<Room> roomRef = room;
            ResourcesLoaderComponent loader = room.AddComponent<ResourcesLoaderComponent>();

            bool alreadyInMap1 = TerrainComponent.ActiveTerrains.Count > 0;
            if (!alreadyInMap1)
            {
                LSUIComponent ui = clientScene.GetComponent<LSUIComponent>();
                if (ui != null)
                {
                    string subtitle = room.IsReplay
                        ? "Loading LockStep Replay Arena..."
                        : (room.IsReconnected ? "Reconnecting to LockStep Arena..." : "Entering Map1 LockStep Arena...");
                    await ui.ShowLoadingAsync(subtitle);
                }

                room = roomRef;
                loader = room.GetComponent<ResourcesLoaderComponent>();
                await loader.LoadSceneAsync(Map1SceneLocation, LoadSceneMode.Single);
            }

            clientScene = clientSceneRef;
            // Ensure Global/Unit container still valid after scene switch
            GlobalComponent globalComponent = clientScene.GetComponent<GlobalComponent>();
            if (globalComponent != null && (globalComponent.Unit == null || !globalComponent.Unit.GameObject.IsValid()))
            {
                globalComponent.Global = SceneFindHelper.Find("Global")?.Transform;
                globalComponent.Unit = SceneFindHelper.Find("Global/Unit")?.Transform;
            }
        }
    }
}
