using XEngine.Runtime;
using YIUIFramework;

namespace ET.Client
{
    [Invoke(EYIUIInvokeType.Sync)]
    public class YIUIInvokeLoadSpriteSyncHandler : AInvokeEntityHandler<YIUIInvokeEntity_LoadSprite, Sprite>
    {
        public override Sprite Handle(Entity entity, YIUIInvokeEntity_LoadSprite args)
        {
            EntityRef<YIUILoadComponent> loadRef = entity.YIUILoad();
            if (loadRef.Entity == null)
            {
                return null;
            }

            return loadRef.Entity.GetComponent<YIUIXAssetsSpriteComponent>()?.GetSprite(args.ResName);
        }
    }

    [Invoke(EYIUIInvokeType.Async)]
    public class YIUIInvokeLoadSpriteAsyncHandler : AInvokeEntityHandler<YIUIInvokeEntity_LoadSprite, ETTask<Sprite>>
    {
        public override async ETTask<Sprite> Handle(Entity entity, YIUIInvokeEntity_LoadSprite args)
        {
            EntityRef<YIUILoadComponent> loadRef = entity.YIUILoad();
            if (loadRef.Entity == null)
            {
                return null;
            }

            YIUIXAssetsSpriteComponent spriteComponent = loadRef.Entity.GetComponent<YIUIXAssetsSpriteComponent>();
            if (spriteComponent == null)
            {
                return null;
            }

            return await spriteComponent.GetSpriteAsync(args.ResName);
        }
    }
}
