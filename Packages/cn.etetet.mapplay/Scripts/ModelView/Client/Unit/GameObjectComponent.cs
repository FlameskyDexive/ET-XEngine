using XEngine.Runtime;

namespace ET.Client
{
    [ComponentOf(typeof(Unit))]
    public class GameObjectComponent: Entity, IAwake, IDestroy
    {
        private GameObject gameObject;

        public GameObject GameObject
        {
            get
            {
                return this.GameObject;
            }
            set
            {
                this.GameObject = value;
                this.Transform = value.Transform;
            }
        }

        public Transform Transform { get; private set; }
    }
}