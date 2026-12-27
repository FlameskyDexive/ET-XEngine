using System;
using CommandLine;
using XEngine.Runtime;
using XEngine.Runtime.Resources;

namespace ET.Client
{
    public class Init : MonoBehaviour
    {
        public override void Start()
        {
            this.StartAsync().Coroutine();
        }

        private async ETTask StartAsync()
        {
            if (this.GameObject != null)
            {
                XEngine.Runtime.Resources.Scene.DontDestroyOnLoad(this.GameObject);
            }

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                Log.Error(e.ExceptionObject.ToString());
            };

            GlobalConfig globalConfig = GameResources.Load<GlobalConfig>("GlobalConfig");
            string sceneName = globalConfig != null && !string.IsNullOrWhiteSpace(globalConfig.SceneName)
                ? globalConfig.SceneName
                : "StateSync";

            string[] args = { $"--SceneName={sceneName}" };
            Parser.Default.ParseArguments<Options>(args)
                    .WithNotParsed(error => throw new Exception($"命令行格式错误! {error}"))
                    .WithParsed((o) => World.Instance.AddSingleton(o));

#if ENABLE_VIEW && XENGINE_EDITOR
            Options.Instance.SingleThread = 1;
#endif

            World.Instance.AddSingleton<Logger>().Log = new XEngineLogger("None");
            ETTask.ExceptionHandler += Log.Error;

            World.Instance.AddSingleton<TimeInfo>();
            World.Instance.AddSingleton<FiberManager>();

            await World.Instance.AddSingleton<ResourcesComponent>().CreatePackageAsync("DefaultPackage", true);

            World.Instance.AddSingleton<CodeLoader>().Start().Coroutine();
        }

        public override void Update()
        {
            ResourcesComponent.Instance?.Tick();
            FiberManager.Instance?.Update();
        }

        public override void LateUpdate()
        {
            FiberManager.Instance?.LateUpdate();
        }

        public override void OnDispose()
        {
            World.Instance?.Dispose();
            base.OnDispose();
        }
    }
}
