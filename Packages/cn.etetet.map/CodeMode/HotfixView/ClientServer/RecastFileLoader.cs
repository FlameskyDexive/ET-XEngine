using System.IO;
using XEngine.Runtime;
using XEngine.Runtime.Resources;

namespace ET
{
    [Invoke]
    public class RecastFileReader : AInvokeHandler<NavmeshComponent.RecastFileLoader, ETTask<byte[]>>
    {
        public override async ETTask<byte[]> Handle(NavmeshComponent.RecastFileLoader args)
        {
            string relPath = $"Packages/cn.etetet.map/Bundles/Recast/{args.Name}.bytes";
            if (Application.IsEditor)
            {
                string fullPath = Path.Combine(ResourcesComponent.GetEditorProjectRoot(), relPath);
                if (File.Exists(fullPath))
                {
                    return File.ReadAllBytes(fullPath);
                }

                if (File.Exists(relPath))
                {
                    return File.ReadAllBytes(relPath);
                }
            }

            TextAsset textAsset = await ResourcesComponent.Instance.LoadAssetAsync<TextAsset>(relPath);
            return textAsset.Bytes;
        }
    }
}
