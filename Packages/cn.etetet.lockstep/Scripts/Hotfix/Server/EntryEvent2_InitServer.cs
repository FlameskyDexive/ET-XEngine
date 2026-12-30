namespace ET.Server
{
    [Event(SceneType.LockStep)]
    public class EntryEvent2_InitServer: AEvent<Scene, EntryEvent2>
    {
        protected override async ETTask Run(Scene root, EntryEvent2 args)
        {
            if (root.Name != null && root.Name.StartsWith("LSBot"))
            {
                return;
            }

            LogMsg.Instance.AddIgnore(typeof(ServiceHeartbeatRequest));
            LogMsg.Instance.AddIgnore(typeof(ServiceHeartbeatResponse));
            
            Fiber fiber = root.Fiber;
            EntityRef<Scene> rootRef = root;
            
            int process = Options.Instance.Process;
            StartProcessConfig startProcessConfig = fiber.GetSingleton<StartProcessConfigCategory>().Get(process);

            // 先看环境变量是否有地址传过来，如果没有，则使用StartProcessConfig的地址跟端口
            World.Instance.AddSingleton<AddressSingleton>();
            AddressHelper.SetInnerIPInnerPortOuterIP(fiber, startProcessConfig);
            
            // 因为bind的地址有可能是0.0.0.0:0,NetInner创建完成会设置具体的地址到AddressSingleton中
            await fiber.CreateFiber(SchedulerType.ThreadPool, 0, IdGenerater.Instance.GenerateId(), SceneType.NetInner,
                $"NetInner@{process}@{Options.Instance.ReplicaIndex}");

            await fiber.CreateFiber(SchedulerType.ThreadPool, 0, IdGenerater.Instance.GenerateId(), SceneType.ServiceDiscoveryAgent,
                $"ServiceDiscoveryAgent@{process}@{Options.Instance.ReplicaIndex}");

            if (startProcessConfig != null)
            {
                // 根据配置创建纤程
                var scenes = fiber.GetSingleton<StartSceneConfigCategory>().GetByProcess(process);
                var knownSceneTypes = SceneTypeSingleton.Instance.GetAll();
                bool hasMatch = false;
                bool hasMap = false;

                foreach (StartSceneConfig startConfig in scenes)
                {
                    if (!knownSceneTypes.ContainsValue(startConfig.SceneType))
                    {
                        continue;
                    }

                    int sceneType = SceneTypeSingleton.Instance.GetSceneType(startConfig.SceneType);
                    if (sceneType == SceneType.Match)
                    {
                        hasMatch = true;
                    }
                    else if (sceneType == SceneType.Map)
                    {
                        hasMap = true;
                    }

                    if (sceneType == SceneType.ServiceDiscovery)
                    {
                        await fiber.CreateFiber(SchedulerType.ThreadPool, 0, startConfig.Id, sceneType,
                            $"{startConfig.Name}@{process}@{Options.Instance.ReplicaIndex}");
                    }
                    else
                    {
                        await fiber.CreateFiber(SchedulerType.ThreadPool, startConfig.Zone, startConfig.Id, sceneType,
                            $"{startConfig.Name}@{process}@{Options.Instance.ReplicaIndex}");
                    }
                }

                // 单进程 Localhost 配置默认不包含 Lockstep 专用 Match/Map 场景时自动补齐
                if (Options.Instance.StartConfig == "Localhost")
                {
                    if (!hasMap)
                    {
                        await fiber.CreateFiber(SchedulerType.ThreadPool, 0, IdGenerater.Instance.GenerateId(), SceneType.Map,
                            $"Map1@{process}@{Options.Instance.ReplicaIndex}");
                    }

                    if (!hasMatch)
                    {
                        await fiber.CreateFiber(SchedulerType.ThreadPool, 0, IdGenerater.Instance.GenerateId(), SceneType.Match,
                            $"Match@{process}@{Options.Instance.ReplicaIndex}");
                    }
                }
            }

            root = rootRef;
            if (Options.Instance.Console == 1)
            {
                root.AddComponent<ConsoleComponent>();
            }
        }
    }
}
