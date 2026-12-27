using System.Collections.Generic;
using XEngine.Runtime.AssetBundles;

namespace ET.Client
{
    public enum LoadSceneMode
    {
        Single = 0,
        Additive = 1,
    }

    /// <summary>
    /// Per-Entity 资源加载器（生命周期跟随 Parent），底层基于 XEngine XAssets。
    /// </summary>
    [ComponentOf]
    public class ResourcesLoaderComponent : Entity, IAwake, IAwake<string>, IDestroy
    {
        public string packageName;
        public Dictionary<string, AssetHandleBase> handlers = new();
    }
}
