using System.Collections.Generic;
using TrueSync;

namespace ET.Server
{
    [MessageHandler(SceneType.RoomRoot)]
    [FriendOf(typeof (RoomServerComponent))]
    public class C2Room_ChangeSceneFinishHandler: MessageHandler<Scene, C2Room_ChangeSceneFinish>
    {
        protected override async ETTask Run(Scene root, C2Room_ChangeSceneFinish message)
        {
            Room room = root.GetComponent<Room>();
            RoomServerComponent roomServerComponent = room.GetComponent<RoomServerComponent>();
            RoomPlayer roomPlayer = room.GetComponent<RoomServerComponent>().GetChild<RoomPlayer>(message.PlayerId);
            roomPlayer.Progress = 100;
            
            if (!roomServerComponent.IsAllPlayerProgress100())
            {
                return;
            }

            EntityRef<Room> roomRef = room;
            await room.Fiber.Root.TimerComponent.WaitAsync(1000);

            room = roomRef;
            Room2C_Start room2CStart = Room2C_Start.Create();
            room2CStart.StartTime = room.GetSingleton<TimeInfo>().ServerNow();

            roomServerComponent = room.GetComponent<RoomServerComponent>();
            List<RoomPlayer> players = new(roomServerComponent.Children.Count);
            foreach (RoomPlayer rp in roomServerComponent.Children.Values)
            {
                players.Add(rp);
            }
            players.Sort((a, b) => a.Id.CompareTo(b.Id));

            int count = players.Count;
            for (int idx = 0; idx < count; idx++)
            {
                RoomPlayer rp = players[idx];
                LockStepUnitInfo lockStepUnitInfo = LockStepUnitInfo.Create();
                lockStepUnitInfo.PlayerId = rp.Id;
                int spawnX = -2 * (count - 1) + idx * 4;
                lockStepUnitInfo.Position = new TSVector(spawnX, 0, 4);
                lockStepUnitInfo.Rotation = TSQuaternion.identity;
                room2CStart.UnitInfo.Add(lockStepUnitInfo);
            }

            room = roomRef;
            room.Init(room2CStart.UnitInfo, room2CStart.StartTime);

            room.AddComponent<LSServerUpdater>();

            RoomMessageHelper.BroadCast(room, room2CStart);
        }
    }
}
