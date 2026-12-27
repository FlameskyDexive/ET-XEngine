using XEngine.Runtime;

namespace ET
{
    public class GameObjectEntityRef : MonoBehaviour
    {
        private EntityRef<Entity> entityRef;

#if XENGINE_EDITOR && ENABLE_VIEW
        public GameObject gameObjectRef;
#endif

        public Entity Entity
        {
            get
            {
                return this.entityRef;
            }
            set
            {
                this.entityRef = value;

#if XENGINE_EDITOR && ENABLE_VIEW
                Entity entity = value;
                this.gameObjectRef = entity?.ViewGO;
#endif
            }
        }
    }
}
