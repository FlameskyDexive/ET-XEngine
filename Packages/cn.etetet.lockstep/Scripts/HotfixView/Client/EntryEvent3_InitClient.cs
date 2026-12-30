using System;
using System.Collections.Generic;
using System.IO;

namespace ET.Client
{
    [Event(SceneType.LockStep)]
    public class EntryEvent3_InitClient: AEvent<Scene, EntryEvent3>
    {
        protected override async ETTask Run(Scene root, EntryEvent3 args)
        {
            if (root.Name != null && root.Name.StartsWith("LSBot"))
            {
                root.AddComponent<PlayerComponent>();
                root.AddComponent<CurrentScenesComponent>();
                return;
            }

            EntityRef<Scene> rootRef = root;
            if (World.Instance.GetSingleton<LSEntitySystemSingleton>() == null)
            {
                World.Instance.AddSingleton<LSEntitySystemSingleton>();
            }

            if (World.Instance.GetSingleton<YIUIEventComponent>() == null)
            {
                World.Instance.AddSingleton<YIUIEventComponent>();
            }

            root.AddComponent<GlobalComponent>();
            root.AddComponent<ResourcesLoaderComponent>();
            root.AddComponent<PlayerComponent>();
            root.AddComponent<CurrentScenesComponent>();

            bool uiOk = await root.AddComponent<YIUIMgrComponent>().Initialize();
            if (!uiOk)
            {
                Log.Warning("LockStep YIUIMgrComponent.Initialize returned false; falling back to scene YIUILayerRoot.");
            }

            root = rootRef;
            root.AddComponent<LSUIComponent>();

            await EventSystem.Instance.PublishAsync(root, new AppStartInitFinish());
        }
    }
}
