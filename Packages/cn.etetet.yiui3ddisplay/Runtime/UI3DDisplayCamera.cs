using System.Collections.Generic;
using XEngine.Runtime;

namespace YIUIFramework
{
    public sealed class UI3DDisplayCamera : MonoBehaviour
    {
        private GameObject m_ShowObject;

        internal GameObject ShowObject
        {
            get => m_ShowObject;
            set
            {
                if (m_ShowObject != null &&
                    m_ShowObject != value)
                {
                    ResetRenderer(m_ShowObject.Transform);
                }

                m_ShowObject = value;
                if (value != null)
                    SetupRenderer(value.Transform);
            }
        }

        private string m_ShowLayer = "Default";

        internal string ShowLayer
        {
            get => m_ShowLayer;
            set
            {
                if (m_ShowLayer != value)
                {
                    m_ShowLayer = value;
                    if (ShowObject != null)
                        SetupRenderer(ShowObject.Transform);
                }
            }
        }

        private static void ResetRenderer(Transform transform)
        {
            var renderers = transform.GameObject.GetComponentsInChildren<MeshRenderer>(true);
            foreach (var renderer in renderers)
            {
                renderer.GameObject.Layer = "Default";
            }
        }

        public void SetupRenderer(Transform transform)
        {
            if (ShowObject == null) return;

            var renderers = transform.GameObject.GetComponentsInChildren<MeshRenderer>(true);
            foreach (var renderer in renderers)
            {
                renderer.GameObject.Layer = ShowLayer;
            }
        }

        public override void OnEnable()
        {
            if (ShowObject != null)
            {
                SetupRenderer(ShowObject.Transform);
            }
        }

        public override void OnDisable()
        {
            if (ShowObject != null)
            {
                ResetRenderer(ShowObject.Transform);
            }
        }
    }
}
