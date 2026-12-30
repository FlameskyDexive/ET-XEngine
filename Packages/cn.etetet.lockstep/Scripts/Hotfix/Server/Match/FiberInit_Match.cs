using System.Net;

namespace ET.Server
{
    [Invoke(SceneType.Match)]
    public class FiberInit_Match: AInvokeHandler<FiberInit, ETTask>
    {
        public override async ETTask Handle(FiberInit fiberInit)
        {
            Scene root = fiberInit.Fiber.Root;
            root.AddComponent<MailBoxComponent, int>(MailBoxType.UnOrderedMessage);
            root.AddComponent<TimerComponent>();
            root.AddComponent<CoroutineLockComponent>();
            root.AddComponent<ProcessInnerSender>();
            root.AddComponent<MessageSender>();
            root.AddComponent<MatchComponent>();
            root.AddComponent<LocationProxyComponent>();
            root.AddComponent<MessageLocationSenderComponent>();

            ServiceDiscoveryProxy serviceDiscoveryProxy = root.AddComponent<ServiceDiscoveryProxy>();
            EntityRef<ServiceDiscoveryProxy> serviceDiscoveryProxyRef = serviceDiscoveryProxy;
            await serviceDiscoveryProxy.RegisterToServiceDiscovery();

            serviceDiscoveryProxy = serviceDiscoveryProxyRef;
            await serviceDiscoveryProxy.SubscribeServiceChange("Location",
                new StringKV()
                {
                    { ServiceMetaKey.SceneType, SceneTypeSingleton.Instance.GetSceneName(SceneType.Location) }
                });

            serviceDiscoveryProxy = serviceDiscoveryProxyRef;
            await serviceDiscoveryProxy.SubscribeServiceChange("Map",
                new StringKV()
                {
                    { ServiceMetaKey.SceneType, SceneTypeSingleton.Instance.GetSceneName(SceneType.Map) },
                    { ServiceMetaKey.Zone, $"{fiberInit.Fiber.Zone}" }
                });
        }
    }
}