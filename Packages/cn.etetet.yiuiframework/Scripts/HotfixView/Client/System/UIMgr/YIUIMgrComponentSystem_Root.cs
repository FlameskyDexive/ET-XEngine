using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime.UI;
using YIUIFramework;

namespace ET.Client
{
    public static partial class YIUIMgrComponentSystem
    {
        internal static async ETTask<bool> InitRoot(this YIUIMgrComponent self)
        {
            #region UICanvasRoot 查找各种组件

            EntityRef<YIUIMgrComponent> selfRef = self;
            self.UIRoot = SceneFindHelper.Find(YIUIConstHelper.Const.UIRootName);
            if (self.UIRoot == null)
            {
                self.UIRoot = await self.GetComponent<YIUILoadComponent>().LoadAssetAsyncInstantiate(YIUIConstHelper.Const.UIRootPkgName, YIUIConstHelper.Const.UIRootName);
            }

            self = selfRef;
            if (self.UIRoot == null)
            {
                Debug.LogError($"初始化错误 没有找到UIRoot");
                return false;
            }

            self.UIRoot.Name = self.UIRoot.Name.Replace("(Clone)", "");
            XEngine.Runtime.Resources.Scene.DontDestroyOnLoad(self.UIRoot);

            //root可修改位置防止与世界3D场景重叠导致不好编辑
            self.UIRoot.Transform.Position = new Vector3(YIUIConstHelper.Const.RootPosOffset, YIUIConstHelper.Const.RootPosOffset, 0);

            self.UICanvas = self.UIRoot.GetComponentInChildren<Canvas>();
            if (self.UICanvas == null)
            {
                Debug.LogError($"初始化错误 没有找到Canvas");
                return false;
            }

            self.UICanvasRoot = self.UICanvas.GameObject;
            self.UICanvasRoot.Transform.LocalScale = Float3.One;

            self.UILayerRoot = self.UICanvasRoot.Transform.FindChildByName(YIUIConstHelper.Const.UILayerRootName)?.GetComponent<RectTransform>();
            if (self.UILayerRoot == null)
            {
                Debug.LogError($"初始化错误 没有找到UILayerRoot");
                return false;
            }

            self.UICamera = self.UICanvasRoot.GetComponentInChildren<Camera>();
            if (self.UICamera == null)
            {
                Debug.LogError($"初始化错误 没有找到UICamera");
                return false;
            }

            var canvas = self.UICanvasRoot.GetComponent<Canvas>();
            if (canvas == null)
            {
                Debug.LogError($"初始化错误 没有找到UICanvasRoot - Canvas");
                return false;
            }

            canvas.RenderMode = RenderMode.ScreenSpaceOverlay;
            canvas.ReferenceResolution = new Float2(YIUIConstHelper.Const.DesignScreenWidth, YIUIConstHelper.Const.DesignScreenHeight);

            #endregion

            //分层
            const int len = (int)EPanelLayer.Count;
            self.m_AllPanelLayer.Clear();
            for (var i = len - 1; i >= 0; i--)
            {
                var layer = new GameObject($"Layer{i}-{(EPanelLayer)i}");
                var rect = layer.AddComponent<RectTransform>();
                rect.Transform.SetParent(self.UILayerRoot.Transform);
                rect.LocalScale = Float3.One;
                rect.Pivot = new Float2(0.5f, 0.5f);
                rect.AnchorMax = Float2.One;
                rect.AnchorMin = Float2.Zero;
                rect.SizeDelta = Float2.Zero;
                rect.LocalRotation = Quaternion.Identity;
                rect.LocalPosition = new Float3(0, 0, i * YIUIConstHelper.Const.LayerDistance);
                var rectDic = new Dictionary<RectTransform, List<PanelInfo>> { { rect, new List<PanelInfo>() } };
                self.m_AllPanelLayer.Add((EPanelLayer)i, rectDic);
            }

            self.GetLayerRect(EPanelLayer.Cache).GameObject.SetActive(false);

            self.InitAddUIBlock(); //所有层级初始化后添加一个终极屏蔽层 可根据API 定时屏蔽UI操作

            // ReSharper disable once Unity.InefficientPropertyAccess
            self.UICamera.Transform.LocalPosition = new Float3(self.UILayerRoot.LocalPosition.X, self.UILayerRoot.LocalPosition.Y, -1000);

            self.UICamera.ClearFlags = CameraClearFlags.Depth;
            self.UICamera.ProjectionMode = Camera.ProjectionType.Orthographic;

            //根据需求可以修改摄像机的远裁剪平面大小 没必要设置的很大
            //UICamera.farClipPlane = ((len + 1) * YIUIMgrComponent.LayerDistance) * UICanvasRoot.Transform.LocalScale.X;

            return true;
        }

        internal static void ResetRoot(this YIUIMgrComponent self)
        {
            if (self.UILayerRoot == null) return;
            for (int i = self.UILayerRoot.Transform.ChildCount - 1; i >= 0; i--)
            {
                XEngine.Runtime.EngineObject.Destroy(self.UILayerRoot.Transform.GetChild(i).GameObject);
            }
        }

        internal static bool ContainsLayerPanelInfo(this YIUIMgrComponent self, EPanelLayer panelLayer, PanelInfo panelInfo)
        {
            var list = self.GetLayerPanelInfoList(panelLayer);
            return list.Contains(panelInfo);
        }

        internal static bool RemoveLayerPanelInfo(this YIUIMgrComponent self, EPanelLayer panelLayer, PanelInfo panelInfo)
        {
            var list = self.GetLayerPanelInfoList(panelLayer);
            return list != null && list.Remove(panelInfo);
        }

        internal static List<PanelInfo> GetLayerPanelInfoList(this YIUIMgrComponent self, EPanelLayer panelLayer)
        {
            self.m_AllPanelLayer.TryGetValue(panelLayer, out var rectDic);
            if (rectDic == null)
            {
                Debug.LogError($"没有这个层级 请检查 {panelLayer}");
                return null;
            }

            //只能有一个所以返回第一个
            foreach (var infoList in rectDic.Values)
            {
                return infoList;
            }

            return null;
        }

        /// <summary>
        /// 获取一个层级对象
        /// </summary>
        /// <param name="self"></param>
        /// <param name="panelLayer"></param>
        /// <returns></returns>
        public static RectTransform GetLayerRect(this YIUIMgrComponent self, EPanelLayer panelLayer)
        {
            self.m_AllPanelLayer.TryGetValue(panelLayer, out var rectDic);
            if (rectDic == null)
            {
                Debug.LogError($"没有这个层级 请检查 {panelLayer}");
                return null;
            }

            //只能有一个所以返回第一个
            foreach (var rect in rectDic.Keys)
            {
                return rect;
            }

            return null;
        }
    }
}