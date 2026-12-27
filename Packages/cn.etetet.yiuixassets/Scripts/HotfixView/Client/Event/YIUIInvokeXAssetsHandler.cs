using XEngine.Runtime.AssetBundles;
using YIUIFramework;

namespace ET.Client
{
    [Invoke]
    public class YIUIInvokeXAssetsHandler : AInvokeEntityHandler<YIUIInvokeEntity_LoadInitialize, ETTask<bool>>
    {
        public override async ETTask<bool> Handle(Entity entity, YIUIInvokeEntity_LoadInitialize args)
        {
            EntityRef<YIUILoadComponent> loadComponentRef = (YIUILoadComponent)entity;
            if (loadComponentRef.Entity == null)
            {
                Log.Error($"LoadComponent is null!");
                return false;
            }

            return await loadComponentRef.Entity.AddComponent<YIUIXAssetsLoadComponent>().Initialize();
        }
    }

    [Invoke(EYIUIInvokeType.Sync)]
    public class YIUIInvokeGetAssetsInfoSyncHandler : AInvokeEntityHandler<YIUIInvokeEntity_GetAssetInfo, AssetLoadInfo>
    {
        public override AssetLoadInfo Handle(Entity entity, YIUIInvokeEntity_GetAssetInfo args)
        {
            return entity.YIUILoad()?.GetComponent<YIUIXAssetsLoadComponent>()?.GetAssetInfo(args.Location, args.AssetType);
        }
    }

    [Invoke(EYIUIInvokeType.Sync)]
    public class YIUIInvokeGetAssetInfoByGUIDSyncHandler : AInvokeEntityHandler<YIUIInvokeEntity_GetAssetInfoByGUID, AssetLoadInfo>
    {
        public override AssetLoadInfo Handle(Entity entity, YIUIInvokeEntity_GetAssetInfoByGUID args)
        {
            return entity.YIUILoad()?.GetComponent<YIUIXAssetsLoadComponent>()?.GetAssetInfoByGUID(args.AssetGUID, args.AssetType);
        }
    }
}
