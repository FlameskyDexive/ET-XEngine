using System;
using System.Collections.Generic;

namespace ET.Server
{
	[MessageHandler(SceneType.Map)]
	public class Match2Map_GetRoomHandler : MessageHandler<Scene, Match2Map_GetRoom, Map2Match_GetRoom>
	{
		protected override async ETTask Run(Scene root, Match2Map_GetRoom request, Map2Match_GetRoom response)
		{
			//RoomManagerComponent roomManagerComponent = root.GetComponent<RoomManagerComponent>();
			
			Fiber fiber = root.Fiber();

			EntityRef<Scene> rootRef = root;
			
			long roomId = IdGenerater.Instance.GenerateId();
			long fiberId = await fiber.CreateFiber(SchedulerType.ThreadPool, roomId, SceneType.RoomRoot, $"RoomRoot_{roomId}");
			root = rootRef;
			ActorId roomRootActorId = new(root.GetSingleton<AddressSingleton>().InnerAddress, new FiberInstanceId(fiberId, 1));

			// 发送消息给房间纤程，初始化
			RoomManager2Room_Init roomManager2RoomInit = RoomManager2Room_Init.Create();
			roomManager2RoomInit.PlayerIds.AddRange(request.PlayerIds);
			root = rootRef;
			await root.GetComponent<MessageSender>().Call(roomRootActorId, roomManager2RoomInit);
			
			response.ActorId = roomRootActorId;
			await ETTask.CompletedTask;
		}
	}
}
