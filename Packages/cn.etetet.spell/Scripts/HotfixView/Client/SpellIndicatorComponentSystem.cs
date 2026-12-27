using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    [EntitySystemOf(typeof(SpellIndicatorComponent))]
    public static partial class SpellIndicatorComponentSystem
    {
        [EntitySystem]
        private static void Awake(this SpellIndicatorComponent self) { }

        [EntitySystem]
        private static void Update(this SpellIndicatorComponent self)
        {
            if (self.Current == null) return;

            if (Input.GetMouseButtonDown(0))
            {
                Float3 pos = self.Current.Position;
                self.Current.GameObject.Enabled = false;
                self.Current.Position = new Float3(10000, 10000, 10000);
                self.Current.LocalScale = Float3.One;
                self.Current = null;
                self.Task?.SetResult(pos);
            }
        }

        public static async ETTask<Float3> WaitPos(this SpellIndicatorComponent self, GameObject go, int radius, int maxDistance)
        {
            self.Task = ETTask<Float3>.Create();

            int key = go.GetHashCode();
            if (!self.Cache.TryGetValue(key, out GameObject gameObject))
            {
                gameObject = go;
                self.Cache.Add(key, gameObject);
            }

            gameObject.Enabled = true;
            gameObject.Transform.LocalScale *= radius / 1000f;
            self.Current = gameObject.Transform;
            self.MaxDistance = maxDistance;

            return await self.Task;
        }

        public static async ETTask<Float3> WaitSpellIndicator(this SpellIndicatorComponent self, TargetSelectorCircle targetSelectorCircle)
        {
            EntityRef<SpellIndicatorComponent> selfRef = self;
            GameObject spellIndicator = await self.Scene().GetComponent<ResourcesLoaderComponent>().LoadAssetAsync<GameObject>(targetSelectorCircle.SpellIndicatorName);
            self = selfRef;
            return await self.WaitPos(spellIndicator, targetSelectorCircle.Radius, targetSelectorCircle.MaxDistance);
        }

        public static async ETTask<Float3> WaitSpellIndicator(this SpellIndicatorComponent self, TargetSelectorPosition targetSelectorPosition)
        {
            EntityRef<SpellIndicatorComponent> selfRef = self;
            GameObject spellIndicator = await self.Scene().GetComponent<ResourcesLoaderComponent>().LoadAssetAsync<GameObject>(targetSelectorPosition.SpellIndicatorName);
            self = selfRef;
            return await self.WaitPos(spellIndicator, targetSelectorPosition.Radius, targetSelectorPosition.MaxDistance);
        }
    }
}
