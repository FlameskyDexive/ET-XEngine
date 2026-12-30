using System;
using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Vector;

namespace ET.Client
{
    [EntitySystemOf(typeof(CombatTextComponent))]
    [FriendOf(typeof(CombatTextComponent))]
    public static partial class CombatTextComponentSystem
    {
        private const float BaseLife = 1.65f;
        private const float CritLife = 1.85f;
        private const float BaseUpSpeed = 72.0f;
        private const float CritUpSpeed = 100.0f;

        [EntitySystem]
        private static void Awake(this CombatTextComponent self)
        {
            GameObject root = new("CombatTextRuntime");
            root.LayerIndex = 5;
            self.RootGameObject = root;
            self.CanvasRect = root.EnsureRectTransform();

            RectTransform layerRt = self.Root()?.YIUIMgr()?.GetLayerRect(YIUIFramework.EPanelLayer.Tips)
                ?? self.Root()?.YIUIMgr()?.GetLayerRect(YIUIFramework.EPanelLayer.Top)
                ?? self.Root()?.YIUIMgr()?.GetLayerRect(YIUIFramework.EPanelLayer.Panel);
            Transform parentTrans = layerRt != null && layerRt.GameObject.IsValid()
                ? layerRt.Transform
                : SceneFindHelper.Find("YIUILayerRoot")?.Transform;

            if (parentTrans != null && parentTrans.GameObject.IsValid())
            {
                self.CanvasRect.Transform.SetParent(parentTrans, false);
                self.Canvas = parentTrans.GameObject.GetComponentInParent<Canvas>();
            }
            else
            {
                XEngine.Runtime.Resources.Scene.DontDestroyOnLoad(root);
                self.Canvas = root.AddComponent<Canvas>();
                self.Canvas.RenderMode = RenderMode.ScreenSpaceOverlay;
                self.Canvas.ReferenceResolution = new Float2(1920f, 1080f);
                self.Canvas.SortOrder = 30000;
            }

            self.CanvasRect.AnchorMin = Float2.Zero;
            self.CanvasRect.AnchorMax = Float2.One;
            self.CanvasRect.Pivot = new Float2(0.5f, 0.5f);
            self.CanvasRect.AnchoredPosition = Float2.Zero;
            self.CanvasRect.SizeDelta = Float2.Zero;
            self.CanvasRect.LocalScale = Float3.One;
        }

        [EntitySystem]
        private static void Destroy(this CombatTextComponent self)
        {
            if (self.RootGameObject == null) return;
            if (self.RootGameObject.IsValid())
            {
                EngineObject.Destroy(self.RootGameObject);
            }
            self.RootGameObject = null;
        }

        [EntitySystem]
        private static void LateUpdate(this CombatTextComponent self)
        {
            if (self.ActiveNodes.Count == 0) return;

            float dt = Time.DeltaTime;
            for (int i = self.ActiveNodes.Count - 1; i >= 0; --i)
            {
                CombatTextNodeData node = self.ActiveNodes[i];
                if (node.GameObject == null || !node.GameObject.IsValid())
                {
                    self.ActiveNodes.RemoveAt(i);
                    continue;
                }

                node.Elapsed += dt;
                float t = Maths.Clamp(node.Elapsed / node.Lifetime, 0f, 1f);
                node.RectTransform.AnchoredPosition += node.Velocity * dt;
                node.Velocity += new Float2(0f, -20f) * dt;

                float alpha = t < 0.70f ? 1.0f : 1.0f - (t - 0.70f) / 0.30f;
                Color color = node.Text.TextColor;
                color.A = alpha;
                node.Text.TextColor = color;
                if (node.ShadowText != null && node.ShadowText.IsValid())
                {
                    Color sc = node.ShadowText.TextColor;
                    sc.A = alpha * 0.85f;
                    node.ShadowText.TextColor = sc;
                }

                float scale = Maths.Lerp(node.StartScale, node.EndScale, Maths.Min(1f, t * 2.5f));
                node.RectTransform.LocalScale = Float3.One * scale;

                if (node.Elapsed < node.Lifetime)
                {
                    self.ActiveNodes[i] = node;
                    continue;
                }

                node.GameObject.Enabled = false;
                self.ActiveNodes.RemoveAt(i);
                self.CachedNodes.Enqueue(node);
            }
        }

        public static void Show(this CombatTextComponent self, Float3 worldPos, string content, Color color, float fontSize, bool critical)
        {
            if (string.IsNullOrEmpty(content)) return;

            Camera cam = FindMainCamera();
            if (cam == null || !cam.IsValid()) return;

            Float4x4 vp = cam.NonJitteredProjectionMatrix * cam.ViewMatrix;
            Float4 clip = Float4x4.TransformPoint(new Float4(worldPos.X, worldPos.Y, worldPos.Z, 1f), vp);
            if (clip.W <= 0.01f) return;

            Float3 ndc = new Float3(clip.X / clip.W, clip.Y / clip.W, clip.Z / clip.W);
            if (ndc.Z < 0f || ndc.Z > 1f || MathF.Abs(ndc.X) > 1.15f || MathF.Abs(ndc.Y) > 1.15f) return;

            float ax = ndc.X * 0.5f + 0.5f;
            float ay = ndc.Y * 0.5f + 0.5f;

            int finalSize = (int)Maths.Max(52f, fontSize);
            CombatTextNodeData node = self.GetNode();
            node.Text.Text = content;
            node.Text.TextColor = color;
            node.Text.Size = finalSize;
            if (node.ShadowText != null && node.ShadowText.IsValid())
            {
                node.ShadowText.Text = content;
                node.ShadowText.TextColor = new Color(0f, 0f, 0f, 0.85f);
                node.ShadowText.Size = finalSize;
            }
            node.Lifetime = critical ? CritLife : BaseLife;
            node.Elapsed = 0f;
            node.StartScale = critical ? 1.45f : 1.25f;
            node.EndScale = 1.0f;

            float jitterX = ((self.ActiveNodes.Count % 5) - 2) * 30f;
            node.RectTransform.AnchorMin = new Float2(ax, ay);
            node.RectTransform.AnchorMax = new Float2(ax, ay);
            node.RectTransform.Pivot = new Float2(0.5f, 0.5f);
            node.RectTransform.SizeDelta = new Float2(280f, 92f);
            node.RectTransform.AnchoredPosition = new Float2(jitterX, 18f);
            node.Velocity = new Float2(jitterX * 0.35f, critical ? CritUpSpeed : BaseUpSpeed);
            node.RectTransform.LocalScale = Float3.One * node.StartScale;
            node.GameObject.Enabled = true;
            self.ActiveNodes.Add(node);
        }

        private static Camera FindMainCamera()
        {
            var camGo = SceneFindHelper.Find("/Global/MainCamera")
                ?? SceneFindHelper.Find("MainCamera")
                ?? SceneFindHelper.Find("/Global/Main Camera")
                ?? SceneFindHelper.Find("Main Camera");
            if (camGo != null && camGo.IsValid())
            {
                Camera cam = camGo.GetComponent<Camera>();
                if (cam != null && cam.IsValid()) return cam;
            }

            var scene = XEngine.Runtime.Resources.Scene.Current;
            if (scene != null)
            {
                foreach (GameObject go in scene.AllObjects)
                {
                    if (go == null || !go.IsValid() || go.Name == "YIUICamera") continue;
                    Camera cam = go.GetComponent<Camera>();
                    if (cam != null && cam.IsValid() && cam.EnabledInHierarchy) return cam;
                }
            }

            return null;
        }

        private static CombatTextNodeData GetNode(this CombatTextComponent self)
        {
            if (self.CachedNodes.Count > 0)
            {
                return self.CachedNodes.Dequeue();
            }

            GameObject go = new("CombatTextNode");
            go.LayerIndex = 5;
            RectTransform rt = go.EnsureRectTransform();
            rt.Transform.SetParent(self.CanvasRect?.Transform, false);
            rt.LocalScale = Float3.One;

            // Shadow rendered first (behind foreground text) for crisp readability over terrain & bright VFX
            GameObject shadowGo = new("Shadow");
            shadowGo.LayerIndex = 5;
            RectTransform shadowRt = shadowGo.EnsureRectTransform();
            shadowRt.Transform.SetParent(rt.Transform, false);
            shadowRt.AnchorMin = Float2.Zero;
            shadowRt.AnchorMax = Float2.One;
            shadowRt.Pivot = new Float2(0.5f, 0.5f);
            shadowRt.AnchoredPosition = new Float2(2.5f, -2.5f);
            shadowRt.SizeDelta = Float2.Zero;
            shadowRt.LocalScale = Float3.One;
            Text shadowText = shadowGo.AddComponent<Text>();
            shadowText.Alignment = TextAlignment.CenterMiddle;
            shadowText.HorizontalOverflow = HorizontalWrapMode.Overflow;
            shadowText.VerticalOverflow = VerticalWrapMode.Overflow;

            GameObject fgGo = new("Label");
            fgGo.LayerIndex = 5;
            RectTransform fgRt = fgGo.EnsureRectTransform();
            fgRt.Transform.SetParent(rt.Transform, false);
            fgRt.AnchorMin = Float2.Zero;
            fgRt.AnchorMax = Float2.One;
            fgRt.Pivot = new Float2(0.5f, 0.5f);
            fgRt.AnchoredPosition = Float2.Zero;
            fgRt.SizeDelta = Float2.Zero;
            fgRt.LocalScale = Float3.One;
            Text text = fgGo.AddComponent<Text>();
            text.Alignment = TextAlignment.CenterMiddle;
            text.HorizontalOverflow = HorizontalWrapMode.Overflow;
            text.VerticalOverflow = VerticalWrapMode.Overflow;

            return new CombatTextNodeData
            {
                GameObject = go,
                RectTransform = rt,
                Text = text,
                ShadowText = shadowText,
            };
        }
    }
}
