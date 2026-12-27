using System;
using XEngine.Echo;
using XEngine.Runtime;

namespace ET
{
    public sealed class PackageInfoAsset : ScriptableObject
    {
        [SerializeField] public int Id;
        [SerializeField] public string Name;
        [SerializeField] public string Version;
        [SerializeField] public string Description;
        [SerializeField] public string DisplayName;
        [SerializeField] public string GitUrl;
    }
}
