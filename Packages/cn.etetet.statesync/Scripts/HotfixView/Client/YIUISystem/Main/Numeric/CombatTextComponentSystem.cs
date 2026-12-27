using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Vector;

namespace ET.Client
{
    [EntitySystemOf(typeof(CombatTextComponent))]
    [FriendOf(typeof(CombatTextComponent))]
    public static partial class CombatTextComponentSystem
    {
        private const float BaseLife = 0.72f;
        private const float CritLife = 0.85f;
        private const float BaseUpSpeed = 120.0f;
        private const float CritUpSpeed = 165.0f;

        [EntitySystem]
        private static void Awake(this CombatTextComponent self)
        {
            GameObject root = new("CombatTextRuntime");
            XEngine.Runtime.Resources.Scene.DontDestroyOnLoad(root);

            self.RootGameObject = root;
            self.Canvas = root.AddComponent<Canvas>();
            self.Canvas.RenderMode = RenderMode.ScreenSpaceOverlay;
            self.Canvas.SortOrder = 30000;
            self.CanvasRect = root.RectTransform;
        }

        [EntitySystem]
        private static void Destroy(this CombatTextComponent self)
        {
            if (self.RootGameObject == null) return;
            XEngine.Runtime.EngineObject.Destroy(self.RootGameObject);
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
                node.Elapsed += dt;

                float t = Maths.Clamp(node.Elapsed / node.Lifetime, 0f, 1f);
                node.RectTransform.AnchoredPosition += node.Velocity * dt;
                node.Velocity += new Float2(0f, 35f) * dt;

                Color color = node.Text.TextColor;
                color.A = 1.0f - t;
                node.Text.TextColor = color;

                float scale = Maths.Lerp(node.StartScale, node.EndScale, t);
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

            CombatTextNodeData node = self.GetNode();
            node.Text.Text = content;
            node.Text.TextColor = color;
            node.Text.Size = (int)fontSize;
            node.Lifetime = critical ? CritLife : BaseLife;
            node.Elapsed = 0;
            node.StartScale = critical ? 1.35f : 1.0f;
            node.EndScale = 1.0f;

            Float2 screenPoint = new Float2(worldPos.X, worldPos.Y);
            node.RectTransform.AnchoredPosition = screenPoint;
            node.Velocity = new Float2(0f, critical ? CritUpSpeed : BaseUpSpeed);
            node.RectTransform.LocalScale = Float3.One * node.StartScale;
            node.GameObject.Enabled = true;
            self.ActiveNodes.Add(node);
        }

        private static CombatTextNodeData GetNode(this CombatTextComponent self)
        {
            if (self.CachedNodes.Count > 0)
            {
                return self.CachedNodes.Dequeue();
            }

            GameObject go = new("CombatTextNode");
            RectTransform rt = go.EnsureRectTransform();
            rt.Transform.SetParent(self.CanvasRect?.Transform, false);
            Text text = go.AddComponent<Text>();
            return new CombatTextNodeData
            {
                GameObject = go,
                RectTransform = rt,
                Text = text,
            };
        }
    }
}
