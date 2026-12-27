using System.Collections.Generic;
using XEngine.Runtime.AssetBundles;

namespace ET.Client
{
    /// <summary>
    /// YIUI 资源管理器 XAssets 扩展（替代原版 YIUIYooAssetsLoadComponent）。
    /// </summary>
    [ComponentOf(typeof(YIUILoadComponent))]
    public class YIUIXAssetsLoadComponent : Entity, IAwake, IDestroy
    {
        public Dictionary<int, AssetHandleBase> m_AllHandle = new();
        public AssetPackage m_Package;
    }
}
