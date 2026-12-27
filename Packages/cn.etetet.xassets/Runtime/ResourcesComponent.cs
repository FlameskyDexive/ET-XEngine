using System;
using System.Collections.Generic;
using System.IO;
using XEngine.Runtime;
using XEngine.Runtime.AssetBundles;
using XEngine.Runtime.Resources;

namespace ET
{
    [AllowInstance]
    public class ResourcesComponent : Singleton<ResourcesComponent>, ISingletonAwake
    {
        private readonly Dictionary<string, AssetPackage> packages = new(StringComparer.Ordinal);
        private AssetPackage defaultPackage;
        private readonly List<AssetHandleBase> activeHandles = new();

        public void Awake()
        {
            XAssets.Initialize();
        }

        public async ETTask CreatePackageAsync(string packageName, bool isDefault = false)
        {
            await ETTask.CompletedTask;
            XAssets.Initialize();

            AssetPackage pkg = XAssets.TryGetPackage(packageName);
            if (pkg == null)
            {
                pkg = XAssets.CreatePackage(packageName);
            }

            this.packages[packageName] = pkg;
            if (isDefault)
            {
                this.defaultPackage = pkg;
            }
        }

        public AssetPackage GetPackage(string packageName = null)
        {
            if (string.IsNullOrEmpty(packageName))
            {
                return this.defaultPackage;
            }

            this.packages.TryGetValue(packageName, out AssetPackage pkg);
            return pkg ?? XAssets.TryGetPackage(packageName);
        }

        public void DestroyPackage(string packageName)
        {
            if (string.IsNullOrEmpty(packageName))
            {
                return;
            }

            if (this.defaultPackage != null && this.defaultPackage.Name == packageName)
            {
                this.defaultPackage = null;
            }

            this.packages.Remove(packageName);
            XAssets.RemovePackage(packageName);
        }

        public async ETTask<T> LoadAssetAsync<T>(string location, string packageName = null) where T : EngineObject
        {
            if (string.IsNullOrEmpty(location))
            {
                return null;
            }

#if XENGINE_EDITOR
            T editorAsset = TryLoadEditorAsset<T>(location);
            if (editorAsset != null)
            {
                return editorAsset;
            }
#endif
            AssetPackage pkg = this.GetPackage(packageName);
            if (pkg == null || pkg.ActiveManifest == null)
            {
                T resAsset = GameResources.Load<T>(location);
                if (resAsset != null)
                {
                    return resAsset;
                }

                throw new Exception($"XAssets package '{packageName ?? "default"}' is not initialized with a manifest for asset '{location}'.");
            }

            AssetHandle handle = pkg.LoadAssetAsync<T>(location);
            await AwaitOperation(handle);
            if (!handle.IsValid)
            {
                string err = handle.Error ?? "unknown error";
                handle.Release();
                throw new Exception($"XAssets LoadAssetAsync<{typeof(T).Name}> failed for '{location}': {err}");
            }

            this.activeHandles.Add(handle);
            return handle.GetAssetObject<T>();
        }

        public async ETTask<Dictionary<string, T>> LoadAllAssetsAsync<T>(string location, string packageName = null) where T : EngineObject
        {
            Dictionary<string, T> result = new(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(location))
            {
                return result;
            }

            AssetPackage pkg = this.GetPackage(packageName);
            if (pkg == null || pkg.ActiveManifest == null)
            {
                return result;
            }

            AllAssetsHandle handle = pkg.LoadAllAssetsAsync<T>(location);
            await AwaitOperation(handle);
            if (!handle.IsValid)
            {
                string err = handle.Error ?? "unknown error";
                handle.Release();
                throw new Exception($"XAssets LoadAllAssetsAsync<{typeof(T).Name}> failed for '{location}': {err}");
            }

            this.activeHandles.Add(handle);
            T[] assets = handle.GetAssetObjects<T>();
            for (int i = 0; i < assets.Length; ++i)
            {
                T asset = assets[i];
                if (asset != null && !string.IsNullOrEmpty(asset.Name))
                {
                    result[asset.Name] = asset;
                }
            }

            return result;
        }

        public async ETTask<byte[]> LoadRawFileBytesAsync(string location, string packageName = null)
        {
            if (string.IsNullOrEmpty(location))
            {
                return Array.Empty<byte>();
            }

#if XENGINE_EDITOR
            if (File.Exists(location))
            {
                return File.ReadAllBytes(location);
            }
#endif
            AssetPackage pkg = this.GetPackage(packageName);
            if (pkg == null || pkg.ActiveManifest == null)
            {
                throw new Exception($"XAssets package '{packageName ?? "default"}' is not initialized with a manifest for raw file '{location}'.");
            }

            RawFileHandle handle = pkg.LoadRawFileAsync(location);
            await AwaitOperation(handle);
            if (!handle.IsValid)
            {
                string err = handle.Error ?? "unknown error";
                handle.Release();
                throw new Exception($"XAssets LoadRawFileBytesAsync failed for '{location}': {err}");
            }

            byte[] bytes = handle.GetRawFileData() ?? Array.Empty<byte>();
            handle.Release();
            return bytes;
        }

        public async ETTask<string> LoadRawFileTextAsync(string location, string packageName = null)
        {
            if (string.IsNullOrEmpty(location))
            {
                return string.Empty;
            }

#if XENGINE_EDITOR
            if (File.Exists(location))
            {
                return File.ReadAllText(location);
            }
#endif
            AssetPackage pkg = this.GetPackage(packageName);
            if (pkg == null || pkg.ActiveManifest == null)
            {
                throw new Exception($"XAssets package '{packageName ?? "default"}' is not initialized with a manifest for raw file '{location}'.");
            }

            RawFileHandle handle = pkg.LoadRawFileAsync(location);
            await AwaitOperation(handle);
            if (!handle.IsValid)
            {
                string err = handle.Error ?? "unknown error";
                handle.Release();
                throw new Exception($"XAssets LoadRawFileTextAsync failed for '{location}': {err}");
            }

            string text = handle.GetRawFileText() ?? string.Empty;
            handle.Release();
            return text;
        }

        public async ETTask<SceneHandle> LoadSceneAsync(string location, LoadSceneMode mode = LoadSceneMode.Single, bool activateOnLoad = true, string packageName = null)
        {
            AssetPackage pkg = this.GetPackage(packageName);
            if (pkg == null || pkg.ActiveManifest == null)
            {
                throw new Exception($"XAssets package '{packageName ?? "default"}' is not initialized with a manifest for scene '{location}'.");
            }

            SceneHandle handle = pkg.LoadSceneAsync(location, mode, activateOnLoad);
            await AwaitOperation(handle);
            if (!handle.IsValid)
            {
                string err = handle.Error ?? "unknown error";
                handle.Release();
                throw new Exception($"XAssets LoadSceneAsync failed for '{location}': {err}");
            }

            this.activeHandles.Add(handle);
            return handle;
        }

        public void UnloadUnusedAssets()
        {
            XAssets.UnloadAllUnusedAssets();
        }

        public void Tick()
        {
            XAssets.Tick();
        }

        protected override void Destroy()
        {
            for (int i = 0; i < this.activeHandles.Count; ++i)
            {
                this.activeHandles[i]?.Release();
            }

            this.activeHandles.Clear();
            this.packages.Clear();
            this.defaultPackage = null;
        }

        private static ETTask AwaitOperation(AssetHandleBase handle)
        {
            if (handle.IsDone)
            {
                return ETTask.CompletedTask;
            }

            ETTask tcs = ETTask.Create(true);
            handle.Completed += _ => tcs.SetResult();
            return tcs;
        }

#if XENGINE_EDITOR
        private static T TryLoadEditorAsset<T>(string location) where T : EngineObject
        {
            if (typeof(T) == typeof(TextAsset) && File.Exists(location))
            {
                byte[] bytes = File.ReadAllBytes(location);
                return new TextAsset(bytes, Path.GetFileName(location)) as T;
            }

            return GameResources.Load<T>(location);
        }
#endif
    }
}
