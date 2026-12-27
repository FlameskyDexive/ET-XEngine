using System.IO;
using XEngine.Runtime.Resources;

namespace ET
{
    [Invoke]
    public class RecastFileReader : AInvokeHandler<NavmeshComponent.RecastFileLoader, ETTask<byte[]>>
    {
        public override async ETTask<byte[]> Handle(NavmeshComponent.RecastFileLoader args)
        {
            await ETTask.CompletedTask;
#if XENGINE_EDITOR
            return File.ReadAllBytes($"Packages/cn.etetet.map/Bundles/Recast/{args.Name}.bytes");
#else
            TextAsset textAsset = await ResourcesComponent.Instance.LoadAssetAsync<TextAsset>($"Packages/cn.etetet.map/Bundles/Recast/{args.Name}.bytes");
            return textAsset.Bytes;
#endif
        }
    }
}
