using YIUIFramework;

namespace ET.Client
{
    [Event(SceneType.All)]
    public class On_YIUIEvent_XAssetsLoad_Completed_SpriteHandler : AEvent<Scene, YIUIEvent_XAssetsLoad_Completed>
    {
        protected override async ETTask Run(Scene scene, YIUIEvent_XAssetsLoad_Completed args)
        {
            YIUIXAssetsLoadComponent load = args.XAssetsLoadRef;
            if (load == null)
            {
                return;
            }

            YIUILoadComponent yiuiLoad = load.GetParent<YIUILoadComponent>();
            if (yiuiLoad == null)
            {
                return;
            }

            YIUIXAssetsSpriteComponent spriteComp = yiuiLoad.GetComponent<YIUIXAssetsSpriteComponent>()
                ?? yiuiLoad.AddComponent<YIUIXAssetsSpriteComponent>();
            await spriteComp.LoadAtlasAsync();
        }
    }
}
