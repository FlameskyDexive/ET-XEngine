using System;
using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime.AssetBundles;
using XEngine.Runtime.Resources;

namespace ET.Client
{
    [EntitySystemOf(typeof(ResourcesLoaderComponent))]
    public static partial class ResourcesLoaderComponentSystem
    {
        [EntitySystem]
        private static void Awake(this ResourcesLoaderComponent self)
        {
            self.packageName = "DefaultPackage";
        }

        [EntitySystem]
        private static void Awake(this ResourcesLoaderComponent self, string packageName)
        {
            self.packageName = packageName;
        }

        [EntitySystem]
        private static void Destroy(this ResourcesLoaderComponent self)
        {
            foreach (var kv in self.handlers)
            {
                kv.Value?.Release();
            }

            self.handlers.Clear();
        }

        public static async ETTask<T> LoadAssetAsync<T>(this ResourcesLoaderComponent self, string location) where T : EngineObject
        {
            EntityRef<ResourcesLoaderComponent> selfRef = self;
            if (self.handlers.TryGetValue(location, out AssetHandleBase existing) && existing is AssetHandle ah)
            {
                return ah.GetAssetObject<T>();
            }

            AssetPackage pkg = ResourcesComponent.Instance.GetPackage(self.packageName);
            if (pkg != null && pkg.ActiveManifest != null)
            {
                AssetHandle handle = pkg.LoadAssetAsync<T>(location);
                await handle;
                self = selfRef;
                self.handlers[location] = handle;
                return handle.GetAssetObject<T>();
            }

            return await ResourcesComponent.Instance.LoadAssetAsync<T>(location, self.packageName);
        }

        public static T LoadAssetSync<T>(this ResourcesLoaderComponent self, string location) where T : EngineObject
        {
            if (self.handlers.TryGetValue(location, out AssetHandleBase existing) && existing is AssetHandle ah)
            {
                return ah.GetAssetObject<T>();
            }

            if (Application.IsEditor)
            {
                T editorAsset = ResourcesComponent.Instance?.TryLoadEditorAssetObject(location, typeof(T)) as T;
                if (editorAsset != null)
                {
                    return editorAsset;
                }
            }
            return GameResources.Load<T>(location);
        }

        public static async ETTask<Dictionary<string, T>> LoadAllAssetsAsync<T>(this ResourcesLoaderComponent self, string location) where T : EngineObject
        {
            return await ResourcesComponent.Instance.LoadAllAssetsAsync<T>(location, self.packageName);
        }

        public static async ETTask LoadSceneAsync(this ResourcesLoaderComponent self, string location, LoadSceneMode loadSceneMode = LoadSceneMode.Single, Action<float> progress = null)
        {
            EntityRef<ResourcesLoaderComponent> selfRef = self;
            if (self.handlers.ContainsKey(location))
            {
                progress?.Invoke(1f);
                return;
            }

            AssetPackage pkg = ResourcesComponent.Instance.GetPackage(self.packageName);
            if (pkg != null && pkg.ActiveManifest != null)
            {
                var mode = loadSceneMode == LoadSceneMode.Additive
                    ? XEngine.Runtime.AssetBundles.LoadSceneMode.Additive
                    : XEngine.Runtime.AssetBundles.LoadSceneMode.Single;
                SceneHandle handle = pkg.LoadSceneAsync(location, mode);
                await handle;
                self = selfRef;
                self.handlers[location] = handle;
            }
            else if (Application.IsEditor)
            {
                await ResourcesComponent.Instance.LoadEditorSceneAsync(location, progress);
                return;
            }

            progress?.Invoke(1f);
        }
    }
}
