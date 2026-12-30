using System;
using XEngine.Runtime;
using YIUIFramework;
using System.Collections.Generic;

namespace ET.Client
{
    public static partial class LobbyPanelComponentSystem
    {
        [EntitySystem]
        private static void YIUIInitialize(this LobbyPanelComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LobbyPanelComponent self)
        {
        }

        [EntitySystem]
        private static async ETTask<bool> YIUIOpen(this LobbyPanelComponent self)
        {
            var ownerGo = self.UIBase?.OwnerGameObject;
            if (ownerGo == null || !ownerGo.IsValid())
            {
                ownerGo = self.UIPanel?.UIBase?.OwnerGameObject;
            }
            if (ownerGo != null && ownerGo.IsValid())
            {
                RefreshImages(ownerGo);
                RefreshImagesDelayedAsync(ownerGo).Forget();
            }
            await ETTask.CompletedTask;
            return true;
        }

        private static void RefreshImages(GameObject ownerGo)
        {
            if (!ownerGo.IsValid()) return;
            foreach (var img in ownerGo.GetComponentsInChildren<Image>())
            {
                if (!img.IsValid()) continue;
                var _ = img.ActiveSprite;
                img.Enabled = false;
                img.Enabled = true;
                img.MarkDirty(UIDirtyFlags.Vertices | UIDirtyFlags.Material);
            }
        }

        private static async XEngine.Async.XTaskVoid RefreshImagesDelayedAsync(GameObject ownerGo)
        {
            for (int i = 0; i < 30; i++)
            {
                await XEngine.Async.XTask.Yield();
                if (!ownerGo.IsValid()) return;
                bool allReady = true;
                foreach (var img in ownerGo.GetComponentsInChildren<Image>())
                {
                    if (!img.IsValid() || img.Sprite.IsExplicitNull) continue;
                    if (img.ActiveSprite == null || img.ActiveSprite.Texture.Res == null)
                    {
                        allReady = false;
                    }
                }
                if (allReady)
                {
                    RefreshImages(ownerGo);
                    return;
                }
            }
            RefreshImages(ownerGo);
        }

        #region YIUIEvent开始

        [YIUIInvoke(LobbyPanelComponent.OnEventEnterMapInvoke)]
        private static async ETTask OnEventEnterMapInvoke(this LobbyPanelComponent self)
        {
            EntityRef<LobbyPanelComponent> selfRef = self;
            await EnterMapHelper.EnterMapAsync(self.Root());
            self = selfRef;
            await self.UIPanel.CloseAsync();
        }

        #endregion YIUIEvent结束
    }
}