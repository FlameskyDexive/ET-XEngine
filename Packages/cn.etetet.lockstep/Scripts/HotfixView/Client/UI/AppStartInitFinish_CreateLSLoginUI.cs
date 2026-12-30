namespace ET.Client
{
    [Event(SceneType.LockStep)]
    public class AppStartInitFinish_CreateLSLoginUI : AEvent<Scene, AppStartInitFinish>
    {
        protected override async ETTask Run(Scene root, AppStartInitFinish args)
        {
            LSUIComponent ui = root.GetComponent<LSUIComponent>();
            if (ui != null)
            {
                await ui.ShowLoginAsync();
            }
        }
    }
}
