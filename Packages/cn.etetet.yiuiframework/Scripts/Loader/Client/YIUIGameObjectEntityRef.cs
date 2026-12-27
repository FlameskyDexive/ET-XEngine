using System;
using XEngine.Runtime;

namespace ET
{
    [AddComponentMenu("")]
    public partial class YIUIGameObjectEntityRef : MonoBehaviour
    {
        public EntityRef<Entity> EntityRef;
        public Entity Entity => EntityRef;

#if ENABLE_VIEW && XENGINE_EDITOR
        [NonSerialized]
        private GameObject m_ViewGO;

        [PropertyOrder(int.MinValue)]
        [ReadOnly]
        [ShowInInspector]
        [HideInEditorMode]
        [LabelText("ViewGO")]
        public GameObject ViewGO
        {
            get
            {
                if (m_ViewGO == null)
                {
                    m_ViewGO = Entity?.ViewGO;
                }

                return m_ViewGO;
            }
        }
#endif
    }
}
