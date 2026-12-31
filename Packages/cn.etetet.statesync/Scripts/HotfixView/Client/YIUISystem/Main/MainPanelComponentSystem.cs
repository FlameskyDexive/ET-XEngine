using System;
using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Vector;
using YIUIFramework;
using System.Collections.Generic;

namespace ET.Client
{
    public static partial class MainPanelComponentSystem
    {
        private const string MinimapPrefabLocation = "Packages/cn.etetet.statesync/Assets/GameRes/YIUI/Main/Prefabs/Map/Minimap.prefab";

        [EntitySystem]
        private static void YIUIInitialize(this MainPanelComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this MainPanelComponent self)
        {
        }

        [EntitySystem]
        private static async ETTask<bool> YIUIOpen(this MainPanelComponent self)
        {
            EntityRef<MainPanelComponent> selfRef = self;
            RectTransform rootRt = self.UIBase?.OwnerRectTransform;
            if (rootRt != null && rootRt.GameObject.IsValid())
            {
                bool hasMinimap = false;
                foreach (GameObject child in rootRt.GameObject.Children)
                {
                    if (child != null && child.IsValid() && child.Name == "Minimap")
                    {
                        hasMinimap = true;
                        break;
                    }
                }

                if (!hasMinimap)
                {
                    ResourcesLoaderComponent loader = self.Scene()?.GetComponent<ResourcesLoaderComponent>();
                    if (loader != null)
                    {
                        GameObject minimapGo = await loader.LoadAssetAsync<GameObject>(MinimapPrefabLocation);
                        self = selfRef;
                        if (self != null && minimapGo != null && minimapGo.IsValid() && self.UIBase?.OwnerRectTransform != null && self.UIBase.OwnerRectTransform.GameObject.IsValid())
                        {
                            minimapGo.Name = "Minimap";
                            RectTransform mrt = minimapGo.EnsureRectTransform();
                            mrt.Transform.SetParent(self.UIBase.OwnerRectTransform.Transform, false);
                            mrt.AnchorMin = new Float2(1f, 1f);
                            mrt.AnchorMax = new Float2(1f, 1f);
                            mrt.Pivot = new Float2(1f, 1f);
                            mrt.SizeDelta = new Float2(168f, 186f);
                            mrt.AnchoredPosition = new Float2(-14f, -18f);
                            mrt.LocalScale = Float3.One;
                            foreach (Text txt in minimapGo.GetComponentsInChildren<Text>())
                            {
                                if (txt != null && txt.IsValid() && txt.GameObject.Name.Contains("Name"))
                                {
                                    txt.Text = "Map1";
                                }
                            }
                        }
                    }
                }
            }

            await ETTask.CompletedTask;
            return true;
        }

        #region YIUIEvent开始
        #endregion YIUIEvent结束
    }
}
