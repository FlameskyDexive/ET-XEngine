using System;
using XEngine.Runtime;
using XEngine.Runtime.AssetBundles;

namespace ET.Client
{
    /// <summary>
    /// YIUI 资源管理器 XAssets 扩展（替代原版 YIUIYooAssetsLoadComponentSystem）。
    /// </summary>
    [FriendOf(typeof(YIUIXAssetsLoadComponent))]
    [EntitySystemOf(typeof(YIUIXAssetsLoadComponent))]
    public static partial class YIUIXAssetsLoadComponentSystem
    {
        [EntitySystem]
        private static void Awake(this YIUIXAssetsLoadComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this YIUIXAssetsLoadComponent self)
        {
            self.ReleaseAllAction();
        }

        public static async ETTask<bool> Initialize(this YIUIXAssetsLoadComponent self, string packageName = "DefaultPackage")
        {
            XAssets.Initialize();
            self.m_Package = XAssets.TryGetPackage(packageName);
            if (self.m_Package == null)
            {
                Log.Error($"XAssets 加载资源包失败: {packageName}");
                return false;
            }

            YIUILoadDI.LoadAssetFunc = self.LoadAssetFunc;
            YIUILoadDI.LoadAssetAsyncFunc = self.LoadAssetAsyncFunc;
            YIUILoadDI.ReleaseAction = self.ReleaseAction;
            YIUILoadDI.VerifyAssetValidityFunc = self.VerifyAssetValidityFunc;
            YIUILoadDI.ReleaseAllAction = self.ReleaseAllAction;

            await EventSystem.Instance.PublishAsync(self.Scene(), new YIUIEvent_XAssetsLoad_Completed
            {
                XAssetsLoadRef = self
            });

            return true;
        }

        private static void ReleaseAction(this YIUIXAssetsLoadComponent self, int hashCode)
        {
            if (!self.m_AllHandle.TryGetValue(hashCode, out AssetHandleBase value))
            {
                return;
            }

            value.Release();
            self.m_AllHandle.Remove(hashCode);
        }

        private static async ETTask<(EngineObject, int)> LoadAssetAsyncFunc(
            this YIUIXAssetsLoadComponent self,
            string arg1,
            string arg2,
            Type arg3)
        {
            if (self.m_Package == null || self.m_Package.ActiveManifest == null)
            {
                if (Application.IsEditor)
                {
                    EngineObject editorAsset = ResourcesComponent.Instance?.TryLoadEditorAssetObject(arg2, arg3, arg1);
                    if (editorAsset != null)
                    {
                        return (editorAsset, 0);
                    }
                }

                EngineObject fallback = GameResources.Load<EngineObject>(arg2);
                return (fallback, 0);
            }

            EntityRef<YIUIXAssetsLoadComponent> selfRef = self;
            AssetHandle handle = self.m_Package.LoadAssetAsync<EngineObject>(arg2);
            if (!handle.IsDone)
            {
                ETTask tcs = ETTask.Create(true);
                handle.Completed += _ => tcs.SetResult();
                await tcs;
            }

            self = selfRef;
            return self.LoadAssetHandle(handle);
        }

        private static (EngineObject, int) LoadAssetFunc(
            this YIUIXAssetsLoadComponent self,
            string arg1,
            string arg2,
            Type arg3)
        {
            if (self.m_Package == null || self.m_Package.ActiveManifest == null)
            {
                if (Application.IsEditor)
                {
                    EngineObject editorAsset = ResourcesComponent.Instance?.TryLoadEditorAssetObject(arg2, arg3, arg1);
                    if (editorAsset != null)
                    {
                        return (editorAsset, 0);
                    }
                }

                EngineObject fallback = GameResources.Load<EngineObject>(arg2);
                return (fallback, 0);
            }

            AssetHandle handle = self.m_Package.LoadAssetSync<EngineObject>(arg2);
            return self.LoadAssetHandle(handle);
        }

        private static (EngineObject, int) LoadAssetHandle(this YIUIXAssetsLoadComponent self, AssetHandle handle)
        {
            if (handle.AssetObject != null)
            {
                int hashCode = handle.GetHashCode();
                self.m_AllHandle[hashCode] = handle;
                return (handle.AssetObject, hashCode);
            }

            handle.Release();
            return (null, 0);
        }

        private static void ReleaseAllAction(this YIUIXAssetsLoadComponent self)
        {
            foreach (AssetHandleBase handle in self.m_AllHandle.Values)
            {
                handle.Release();
            }

            self.m_AllHandle.Clear();
        }

        private static bool VerifyAssetValidityFunc(this YIUIXAssetsLoadComponent self, string arg1, string arg2)
        {
            if (self.m_Package?.ActiveManifest == null)
            {
                if (Application.IsEditor && ResourcesComponent.Instance != null && ResourcesComponent.Instance.TryResolveEditorAssetGuid(arg2, arg1, out _))
                {
                    return true;
                }

                return GameResources.Exists(arg2);
            }

            return self.m_Package.ActiveManifest.TryGetAssetByAddress(arg2, out _);
        }

        public static AssetPackage GetPackage(this YIUIXAssetsLoadComponent self)
        {
            return self.m_Package;
        }

        public static AssetLoadInfo GetAssetInfo(this YIUIXAssetsLoadComponent self, string location, Type type = null)
        {
            if (self.m_Package?.ActiveManifest == null || string.IsNullOrEmpty(location))
            {
                return null;
            }

            if (self.m_Package.ActiveManifest.TryGetAssetByAddress(location, out ManifestAsset asset))
            {
                return new AssetLoadInfo
                {
                    Asset = asset,
                    AssetType = type ?? typeof(EngineObject),
                    Address = asset.Address,
                };
            }

            return null;
        }

        public static AssetLoadInfo GetAssetInfoByGUID(this YIUIXAssetsLoadComponent self, string assetGUID, Type type = null)
        {
            if (self.m_Package?.ActiveManifest == null || !Guid.TryParse(assetGUID, out Guid guid))
            {
                return null;
            }

            if (self.m_Package.ActiveManifest.TryGetAssetByGuid(guid, out ManifestAsset asset))
            {
                return new AssetLoadInfo
                {
                    Asset = asset,
                    AssetType = type ?? typeof(EngineObject),
                    Address = asset.Address,
                };
            }

            return null;
        }
    }
}
