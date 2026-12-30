namespace ET.Client
{
    [Event(SceneType.LockStep)]
    public class LoginFinish_CreateLSLobbyUI : AEvent<Scene, LoginFinish>
    {
        protected override async ETTask Run(Scene root, LoginFinish args)
        {
            LSUIComponent ui = root.GetComponent<LSUIComponent>();
            if (ui != null)
            {
                await ui.ShowLobbyAsync();
            }
        }
    }
}
