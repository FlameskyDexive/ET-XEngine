namespace ET.Client
{
    [MessageHandler(SceneType.LockStep)]
    public class Room2C_CheckHashFailHandler: MessageHandler<Scene, Room2C_CheckHashFail>
    {
        protected override async ETTask Run(Scene root, Room2C_CheckHashFail message)
        {
            Room room = root.GetComponent<Room>();
            if (room != null)
            {
                room.HashFailCount++;
            }

            LSWorld serverWorld = MemoryPackHelper.Deserialize(typeof(LSWorld), message.LSWorldBytes, 0, message.LSWorldBytes.Length) as LSWorld;
            using (root.AddChild(serverWorld))
            {
                Log.Error($"check hash fail, server: {message.Frame} {serverWorld.ToJson()}");
            }

            if (room != null)
            {
                LSWorld clientWorld = room.GetLSWorld(SceneType.LockStepClient, message.Frame);
                using (root.AddChild(clientWorld))
                {
                    Log.Error($"check hash fail, client: {message.Frame} {clientWorld.ToJson()}");
                }
            }
            
            await ETTask.CompletedTask;
        }
    }
}