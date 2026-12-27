using System;
using XEngine.Runtime;

namespace ET.Client
{
    [FriendOf(typeof(YIUILoadComponent))]
    public static partial class YIUILoadComponentSystem
    {
        internal static T LoadAsset<T>(this YIUILoadComponent self, string resName) where T : EngineObject
        {
            return self.LoadAsset<T>("", resName);
        }

        internal static async ETTask<T> LoadAssetAsync<T>(this YIUILoadComponent self, string resName) where T : EngineObject
        {
            return await self.LoadAssetAsync<T>("", resName);
        }

        internal static void LoadAssetAsync<T>(this YIUILoadComponent self, string resName, Action<T> action) where T : EngineObject
        {
            self.LoadAssetAsync<T>("", resName, action);
        }

        internal static bool VerifyAssetValidity(this YIUILoadComponent self, string resName)
        {
            return self.VerifyAssetValidity("", resName);
        }

        internal static EngineObject LoadAsset(this YIUILoadComponent self, string resName, Type assetType)
        {
            return self.LoadAsset("", resName, assetType);
        }

        internal static async ETTask<EngineObject> LoadAssetAsync(this YIUILoadComponent self, string resName, Type assetType)
        {
            return await self.LoadAssetAsync("", resName, assetType);
        }

        internal static void LoadAssetAsync(this YIUILoadComponent self, string resName, Type assetType, Action<EngineObject> action)
        {
            self.LoadAssetAsync("", resName, assetType, action);
        }
    }
}
