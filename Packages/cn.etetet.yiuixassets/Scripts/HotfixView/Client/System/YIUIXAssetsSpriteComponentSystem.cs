using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime.AssetBundles;
using YIUIFramework;

namespace ET.Client
{
    [FriendOf(typeof(YIUIXAssetsSpriteComponent))]
    [EntitySystemOf(typeof(YIUIXAssetsSpriteComponent))]
    public static partial class YIUIXAssetsSpriteComponentSystem
    {
        [EntitySystem]
        private static void Awake(this YIUIXAssetsSpriteComponent self)
        {
            self.m_YIUILoadRef = self.GetParent<YIUILoadComponent>();
        }

        public static async ETTask LoadAtlasAsync(this YIUIXAssetsSpriteComponent self)
        {
            if (Application.IsEditor)
            {
                AssetPackage pkg = ResourcesComponent.Instance?.GetPackage();
                if ((pkg == null || pkg.ActiveManifest == null) &&
                    (ResourcesComponent.Instance == null || !ResourcesComponent.Instance.TryResolveEditorAssetGuid(YIUIConstAsset.AtlasDataName, null, out _)))
                {
                    return;
                }
            }

            EntityRef<YIUIXAssetsSpriteComponent> selfRef = self;
            YIUIAtlasData atlasData = await ResourcesComponent.Instance.LoadAssetAsync<YIUIAtlasData>(YIUIConstAsset.AtlasDataName);
            if (atlasData == null || atlasData.Infos == null)
            {
                return;
            }

            self = selfRef;
            self.m_SpritePathMap.Clear();
            foreach (YIUIAtlasInfo info in atlasData.Infos)
            {
                if (info?.SpriteNames == null)
                {
                    continue;
                }

                foreach (string spriteName in info.SpriteNames)
                {
                    self.m_SpritePathMap[spriteName] = info.AtlasName;
                }
            }
        }

        public static string GetSpriteAtlasPath(this YIUIXAssetsSpriteComponent self, string spriteName)
        {
            return self.m_SpritePathMap.GetValueOrDefault(spriteName);
        }

        public static Sprite GetSprite(this YIUIXAssetsSpriteComponent self, string spriteName)
        {
            Sprite sprite = self.YIUILoad.LoadAsset<Sprite>(spriteName);
            if (sprite == null)
            {
                Log.Error($"加载失败 没有这个资源 图片无法加载 请检查 {spriteName}");
            }

            return sprite;
        }

        public static async ETTask<Sprite> GetSpriteAsync(this YIUIXAssetsSpriteComponent self, string spriteName)
        {
            Sprite sprite = await self.YIUILoad.LoadAssetAsync<Sprite>(spriteName);
            if (sprite == null)
            {
                Log.Error($"加载失败 没有这个资源 图片无法加载 请检查 {spriteName}");
            }

            return sprite;
        }

        public static void ReleaseSprite(this YIUIXAssetsSpriteComponent self, Sprite sprite)
        {
            if (sprite == null)
            {
                return;
            }

            if (self.m_LoadedSprites.TryGetValue(sprite, out EngineObject owner))
            {
                self.m_LoadedSprites.Remove(sprite);
                self.YIUILoad.Release(owner);
            }
            else
            {
                self.YIUILoad.Release(sprite);
            }
        }
    }
}
