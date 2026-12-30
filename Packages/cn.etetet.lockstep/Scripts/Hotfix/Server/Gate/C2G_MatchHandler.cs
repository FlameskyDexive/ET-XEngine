namespace ET.Server
{
	[MessageSessionHandler(SceneType.Gate)]
	public class C2G_MatchHandler : MessageSessionHandler<C2G_Match, G2C_Match>
	{
		protected override async ETTask Run(Session session, C2G_Match request, G2C_Match response)
		{
			EntityRef<Session> sessionRef = session;
			Player player = session.GetComponent<SessionPlayerComponent>().Player;
			long playerId = player.Id;
			EntityRef<Player> playerRef = player;
			if (player.GetComponent<MailBoxComponent>() == null)
			{
				player.AddComponent<MailBoxComponent, int>(MailBoxType.UnOrderedMessage);
				await player.AddLocation(LocationType.Player);
				player = playerRef;
				PlayerSessionComponent playerSessionComponent = player.GetComponent<PlayerSessionComponent>();
				await playerSessionComponent.AddLocation(LocationType.GateSession);
			}

			session = sessionRef;
            Fiber fiber = session.Fiber();
			Scene root = session.Root();
			EntityRef<Scene> rootRef = root;

			ActorId matchActorId = default;
			ServiceDiscoveryProxy serviceDiscoveryProxy = root.GetComponent<ServiceDiscoveryProxy>();
			if (serviceDiscoveryProxy != null)
			{
				EntityRef<ServiceDiscoveryProxy> sdpRef = serviceDiscoveryProxy;
				if (serviceDiscoveryProxy.GetBySceneType(SceneType.Match).Count == 0)
				{
					await serviceDiscoveryProxy.SubscribeServiceChange("Match",
						new StringKV()
						{
							{ ServiceMetaKey.SceneType, SceneTypeSingleton.Instance.GetSceneName(SceneType.Match) },
							{ ServiceMetaKey.Zone, $"{fiber.Zone}" }
						});
					serviceDiscoveryProxy = sdpRef;
				}

				if (serviceDiscoveryProxy != null && serviceDiscoveryProxy.GetBySceneType(SceneType.Match).Count > 0)
				{
					matchActorId = await serviceDiscoveryProxy.ResolveServiceActorIdByRouteKeyAsync(SceneType.Match, playerId);
				}
			}

			if (matchActorId == default)
			{
				StartSceneConfig startSceneConfig = fiber.GetSingleton<StartSceneConfigCategory>().GetOneBySceneType(fiber.Zone, SceneType.Match);
				matchActorId = startSceneConfig.GetActorId(fiber);
			}

			G2Match_Match g2MatchMatch = G2Match_Match.Create();
			g2MatchMatch.Id = playerId;
			root = rootRef;
			await root.GetComponent<MessageSender>().Call(matchActorId, g2MatchMatch);
		}
	}
}
