using XEngine.Runtime;

namespace YIUIFramework
{
    /// <summary>
    /// 用于记录原始层与渲染器可见性（适配 XEngine MeshRenderer）。
    /// </summary>
    public sealed class UI3DDisplayRecord : MonoBehaviour
    {
        private string m_Layer;
        private bool m_Visible;
        private MeshRenderer m_AttachRenderer;
        private UI3DDisplayCamera m_ShowCamera;

        internal void Initialize(MeshRenderer renderer, UI3DDisplayCamera camera)
        {
            this.m_AttachRenderer = renderer;
            this.m_ShowCamera = camera;
            this.m_Layer = renderer.GameObject.Layer;
            this.m_Visible = renderer.Enabled;
        }

        public override void OnDispose()
        {
            if (this.m_AttachRenderer != null)
            {
                this.m_AttachRenderer.Enabled = this.m_Visible;
            }

            if (this.GameObject != null)
            {
                this.GameObject.Layer = this.m_Layer;
            }

            base.OnDispose();
        }
    }
}
