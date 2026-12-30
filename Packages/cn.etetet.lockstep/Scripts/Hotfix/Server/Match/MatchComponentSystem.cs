using System;
using System.Collections.Generic;

namespace ET.Server
{

    [FriendOf(typeof(MatchComponent))]
    public static partial class MatchComponentSystem
    {
        public static async ETTask Match(this MatchComponent self, long playerId)
        {
            if (self.waitMatchPlayers.Contains(playerId))
            {
                return;
            }
            
            self.waitMatchPlayers.Add(playerId);

            if (self.waitMatchPlayers.Count < LSConstValue.MatchCount)
            {
                return;
            }
            
            // 申请一个房间
            Fiber fiber = self.Fiber();
            Scene root = self.Root();
            EntityRef<Scene> rootRef = root;

            ActorId mapActorId = default;
            ServiceDiscoveryProxy serviceDiscoveryProxy = root.GetComponent<ServiceDiscoveryProxy>();
            if (serviceDiscoveryProxy != null)
            {
                List<ServiceInfo> mapServices = serviceDiscoveryProxy.GetBySceneType(SceneType.Map);
                if (mapServices.Count > 0)
                {
                    mapActorId = RandomGenerator.RandomArray(mapServices).ActorId;
                }
            }

            if (mapActorId == default)
            {
                List<StartSceneConfig> maps = fiber.GetSingleton<StartSceneConfigCategory>().GetBySceneType(self.Zone(), SceneType.Map);
                StartSceneConfig startSceneConfig = RandomGenerator.RandomArray(maps);
                mapActorId = startSceneConfig.GetActorId(fiber);
            }

            Match2Map_GetRoom match2MapGetRoom = Match2Map_GetRoom.Create();
            List<long> matchedPlayerIds = new(self.waitMatchPlayers.Count);
            foreach (long id in self.waitMatchPlayers)
            {
                match2MapGetRoom.PlayerIds.Add(id);
                matchedPlayerIds.Add(id);
            }
            
            self.waitMatchPlayers.Clear();

            Map2Match_GetRoom map2MatchGetRoom = await root.GetComponent<MessageSender>().Call(
                mapActorId, match2MapGetRoom) as Map2Match_GetRoom;

            Match2G_NotifyMatchSuccess match2GNotifyMatchSuccess = Match2G_NotifyMatchSuccess.Create();
            match2GNotifyMatchSuccess.ActorId = map2MatchGetRoom.ActorId;
            root = rootRef;
            MessageLocationSenderComponent messageLocationSenderComponent = root.GetComponent<MessageLocationSenderComponent>();
            
            foreach (long id in matchedPlayerIds)
            {
                messageLocationSenderComponent.Get(LocationType.Player).Send(id, match2GNotifyMatchSuccess);
                // 等待进入房间的确认消息，如果超时要通知所有玩家退出房间，重新匹配
            }
        }
    }

}
