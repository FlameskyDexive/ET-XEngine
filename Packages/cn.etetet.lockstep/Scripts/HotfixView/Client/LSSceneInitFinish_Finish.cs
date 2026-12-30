namespace ET.Client
{
    [Event(SceneType.LockStep)]
    public class LSSceneInitFinish_Finish: AEvent<Scene, LSSceneInitFinish>
    {
        protected override async ETTask Run(Scene clientScene, LSSceneInitFinish args)
        {
            EntityRef<Scene> clientSceneRef = clientScene;
            if (clientScene.Name != null && clientScene.Name.StartsWith("LSBot"))
            {
                return;
            }

            Room room = clientScene.GetComponent<Room>();
            EntityRef<Room> roomRef = room;
            
            await room.AddComponent<LSUnitViewComponent>().InitAsync();
            
            room = roomRef;
            room.AddComponent<LSCameraComponent>();

            if (!room.IsReplay)
            {
                room.AddComponent<LSOperaComponent>();
            }

            clientScene = clientSceneRef;
            room = roomRef;
            LSUIComponent ui = clientScene.GetComponent<LSUIComponent>();
            ui?.ShowRoomHud(room);

            await ETTask.CompletedTask;
        }
    }
}
