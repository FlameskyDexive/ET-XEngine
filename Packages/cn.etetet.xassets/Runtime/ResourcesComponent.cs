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

            if (Application.IsEditor)
            {
                T editorAsset = TryLoadEditorAsset<T>(location);
                if (editorAsset != null)
                {
                    return editorAsset;
                }
            }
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

            if (Application.IsEditor)
            {
                if (File.Exists(location))
                {
                    return File.ReadAllBytes(location);
                }

                string editorRawPath = ResolveEditorProjectPath(location);
                if (editorRawPath != null && File.Exists(editorRawPath))
                {
                    return File.ReadAllBytes(editorRawPath);
                }
            }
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

            if (Application.IsEditor)
            {
                if (File.Exists(location))
                {
                    return File.ReadAllText(location);
                }

                string editorTextPath = ResolveEditorProjectPath(location);
                if (editorTextPath != null && File.Exists(editorTextPath))
                {
                    return File.ReadAllText(editorTextPath);
                }
            }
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

        private static readonly object s_editorIndexLock = new();
        private static Dictionary<string, Guid> s_editorPathToGuid;
        private static Dictionary<string, Guid> s_editorNameToGuid;
        private static readonly Dictionary<Guid, Sprite> s_editorSpriteCache = new();

        public static string GetEditorProjectRoot()
        {
            // 1. Walk up from the loaded script assembly (Library/ScriptAssemblies/.loaded/ET.XAssets_*.dll -> project root).
            string asmLoc = typeof(ResourcesComponent).Assembly.Location;
            if (!string.IsNullOrEmpty(asmLoc))
            {
                DirectoryInfo dir = Directory.GetParent(asmLoc);
                while (dir != null)
                {
                    if (Directory.Exists(Path.Combine(dir.FullName, "Assets")) &&
                        Directory.Exists(Path.Combine(dir.FullName, "Packages")))
                    {
                        return dir.FullName;
                    }

                    dir = dir.Parent;
                }
            }

            // 2. Check Application.DataPath and Environment.CurrentDirectory.
            string dataPath = Application.DataPath;
            if (!string.IsNullOrEmpty(dataPath) && Directory.Exists(Path.Combine(dataPath, "Assets")))
            {
                return dataPath;
            }

            return Environment.CurrentDirectory;
        }

        private static string ResolveEditorProjectPath(string location)
        {
            if (string.IsNullOrEmpty(location))
            {
                return null;
            }

            string root = GetEditorProjectRoot();
            string direct = Path.Combine(root, location);
            if (File.Exists(direct))
            {
                return direct;
            }

            if (location.StartsWith("Packages/", StringComparison.OrdinalIgnoreCase) ||
                location.StartsWith("Packages\\", StringComparison.OrdinalIgnoreCase))
            {
                string migrated = Path.Combine(root, "Assets", "Migrated", location.Substring("Packages/".Length));
                if (File.Exists(migrated))
                {
                    return migrated;
                }
            }

            return null;
        }

        private static void EnsureEditorAssetIndex()
        {
            if (s_editorPathToGuid != null)
            {
                return;
            }

            lock (s_editorIndexLock)
            {
                if (s_editorPathToGuid != null)
                {
                    return;
                }

                Dictionary<string, Guid> byPath = new(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, Guid> byName = new(StringComparer.OrdinalIgnoreCase);

                string projectRoot = GetEditorProjectRoot();
                IndexMetaRoot(Path.Combine(projectRoot, "Assets", "Migrated"), projectRoot, byPath, byName, overwrite: true);
                IndexMetaRoot(Path.Combine(projectRoot, "Assets"), projectRoot, byPath, byName, overwrite: false);
                IndexMetaRoot(Path.Combine(projectRoot, "Packages"), projectRoot, byPath, byName, overwrite: false);

                s_editorPathToGuid = byPath;
                s_editorNameToGuid = byName;
                Log.Info($"EditorAssetIndex initialized: root='{projectRoot}', paths={byPath.Count}, names={byName.Count}");
            }
        }

        private static void IndexMetaRoot(string rootDir, string projectRoot, Dictionary<string, Guid> byPath, Dictionary<string, Guid> byName, bool overwrite)
        {
            if (!Directory.Exists(rootDir))
            {
                return;
            }

            foreach (string metaPath in Directory.EnumerateFiles(rootDir, "*.meta", SearchOption.AllDirectories))
            {
                string assetPath = metaPath.Substring(0, metaPath.Length - 5);
                if (!File.Exists(assetPath))
                {
                    continue;
                }

                if (!TryReadMetaGuid(metaPath, out Guid guid))
                {
                    continue;
                }

                string rel = Path.GetRelativePath(projectRoot, assetPath).Replace('\\', '/');
                RegisterKey(byPath, rel, guid, overwrite);

                string relNoExt = StripExtension(rel);
                RegisterKey(byPath, relNoExt, guid, overwrite);

                // Also index Unity-style "Packages/..." alias for "Assets/Migrated/..."
                if (rel.StartsWith("Assets/Migrated/", StringComparison.OrdinalIgnoreCase))
                {
                    string pkgRel = "Packages/" + rel.Substring("Assets/Migrated/".Length);
                    RegisterKey(byPath, pkgRel, guid, overwrite);
                    RegisterKey(byPath, StripExtension(pkgRel), guid, overwrite);
                }

                string ext = Path.GetExtension(assetPath);
                if (ext.Equals(".prefab", StringComparison.OrdinalIgnoreCase) ||
                    ext.Equals(".scene", StringComparison.OrdinalIgnoreCase) ||
                    ext.Equals(".asset", StringComparison.OrdinalIgnoreCase) ||
                    ext.Equals(".bytes", StringComparison.OrdinalIgnoreCase) ||
                    ext.Equals(".png", StringComparison.OrdinalIgnoreCase))
                {
                    string baseName = Path.GetFileNameWithoutExtension(assetPath);
                    // Prioritize .prefab / .scene over .png if basenames collide
                    bool prefer = overwrite && (ext.Equals(".prefab", StringComparison.OrdinalIgnoreCase) ||
                                                ext.Equals(".scene", StringComparison.OrdinalIgnoreCase));
                    RegisterKey(byName, baseName, guid, prefer);
                    RegisterKey(byName, baseName + ext, guid, overwrite);
                }
            }
        }

        private static void RegisterKey(Dictionary<string, Guid> dict, string key, Guid guid, bool overwrite)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            if (overwrite || !dict.ContainsKey(key))
            {
                dict[key] = guid;
            }
        }

        private static string StripExtension(string path)
        {
            int dot = path.LastIndexOf('.');
            int slash = path.LastIndexOf('/');
            return dot > slash ? path.Substring(0, dot) : path;
        }

        private static bool TryReadMetaGuid(string metaPath, out Guid guid)
        {
            guid = Guid.Empty;
            try
            {
                string content = File.ReadAllText(metaPath);
                int idx = content.IndexOf("\"guid\"", StringComparison.Ordinal);
                if (idx < 0)
                {
                    return false;
                }

                int colon = content.IndexOf(':', idx);
                int q1 = content.IndexOf('"', colon + 1);
                int q2 = content.IndexOf('"', q1 + 1);
                if (q1 < 0 || q2 <= q1)
                {
                    return false;
                }

                return Guid.TryParse(content.Substring(q1 + 1, q2 - q1 - 1), out guid);
            }
            catch
            {
                return false;
            }
        }

        public bool TryResolveEditorAssetGuid(string location, string pkgName, out Guid guid)
        {
            guid = Guid.Empty;
            if (string.IsNullOrEmpty(location))
            {
                return false;
            }

            EnsureEditorAssetIndex();
            string norm = location.Replace('\\', '/');

            if (s_editorPathToGuid.TryGetValue(norm, out guid))
            {
                return true;
            }

            if (s_editorPathToGuid.TryGetValue(StripExtension(norm), out guid))
            {
                return true;
            }

            if (!string.IsNullOrEmpty(pkgName))
            {
                string yiuiCandidate = $"Assets/Migrated/cn.etetet.statesync/Assets/GameRes/YIUI/{pkgName}/Prefabs/{norm}.prefab";
                if (s_editorPathToGuid.TryGetValue(yiuiCandidate, out guid))
                {
                    return true;
                }
            }

            if (s_editorNameToGuid.TryGetValue(norm, out guid))
            {
                return true;
            }

            string fileName = Path.GetFileName(norm);
            if (!string.IsNullOrEmpty(fileName) && s_editorNameToGuid.TryGetValue(fileName, out guid))
            {
                return true;
            }

            string baseName = Path.GetFileNameWithoutExtension(norm);
            if (!string.IsNullOrEmpty(baseName) && s_editorNameToGuid.TryGetValue(baseName, out guid))
            {
                return true;
            }

            return false;
        }

        public EngineObject TryLoadEditorAssetObject(string location, Type expectedType, string pkgName = null)
        {
            if (string.IsNullOrEmpty(location))
            {
                return null;
            }

            if (expectedType == typeof(TextAsset))
            {
                string rawPath = File.Exists(location) ? location : ResolveEditorProjectPath(location);
                if (rawPath != null && File.Exists(rawPath))
                {
                    byte[] bytes = File.ReadAllBytes(rawPath);
                    return new TextAsset(bytes, Path.GetFileName(rawPath));
                }
            }

            if (TryResolveEditorAssetGuid(location, pkgName, out Guid guid))
            {
                EngineObject loaded = AssetDatabase.Get(guid);
                if (loaded != null)
                {
                    if (expectedType == typeof(GameObject) && loaded is PrefabAsset prefab)
                    {
                        return prefab.Instantiate();
                    }

                    if (expectedType == typeof(Sprite) && loaded is Texture2D texture)
                    {
                        lock (s_editorSpriteCache)
                        {
                            if (!s_editorSpriteCache.TryGetValue(guid, out Sprite cachedSprite) || cachedSprite == null || cachedSprite.IsDisposed)
                            {
                                // Prefer the imported Sprite sub-asset (generated by TextureImporter) so Texture AssetRef resolves cleanly.
                                Guid derivedSubGuid = DeriveSubAssetGuid(guid, texture.Name ?? Path.GetFileNameWithoutExtension(location));
                                if (AssetDatabase.Get(derivedSubGuid) is Sprite subSprite && !subSprite.IsDisposed)
                                {
                                    cachedSprite = subSprite;
                                }
                                else
                                {
                                    cachedSprite = Sprite.CreateFullTexture(texture);
                                }
                                s_editorSpriteCache[guid] = cachedSprite;
                            }

                            return cachedSprite;
                        }
                    }

                    return loaded;
                }
            }

            return GameResources.Load<EngineObject>(location);
        }

        private static Guid DeriveSubAssetGuid(Guid parentGuid, string subAssetName)
        {
            byte[] parentBytes = parentGuid.ToByteArray();
            byte[] nameBytes = System.Text.Encoding.UTF8.GetBytes(subAssetName ?? string.Empty);
            byte[] combined = new byte[parentBytes.Length + nameBytes.Length];
            parentBytes.CopyTo(combined, 0);
            nameBytes.CopyTo(combined, parentBytes.Length);
            byte[] hash = System.Security.Cryptography.SHA256.HashData(combined);
            return new Guid(hash.AsSpan(0, 16));
        }

        public async ETTask LoadEditorSceneAsync(string location, Action<float> progress = null)
        {
            if (TryResolveEditorAssetGuid(location, null, out Guid guid))
            {
                var op = XEngine.Runtime.Resources.Scene.LoadSceneAsync(guid);
                if (!op.IsDone)
                {
                    ETTask tcs = ETTask.Create(true);
                    op.completed += _ => tcs.SetResult();
                    await tcs;
                }

                if (op.Error != null)
                {
                    throw new Exception($"Editor scene load failed for '{location}' ({guid}): {op.Error.Message}", op.Error);
                }
            }
            else
            {
                Log.Warning($"LoadEditorSceneAsync: scene '{location}' not found in Editor asset index.");
            }

            progress?.Invoke(1f);
        }

        private T TryLoadEditorAsset<T>(string location) where T : EngineObject
        {
            return TryLoadEditorAssetObject(location, typeof(T)) as T;
        }
    }
}
