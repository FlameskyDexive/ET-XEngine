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

            var mainCam = FindMainCamera();
            if (mainCam != null && mainCam.IsValid())
            {
                float sw = mainCam.PixelWidth > 0 ? mainCam.PixelWidth : 1280f;
                float sh = mainCam.PixelHeight > 0 ? mainCam.PixelHeight : 720f;
                var mousePos = Input.MousePosition;
                var ray = mainCam.ScreenPointToRay(new Float2(mousePos.X, mousePos.Y), new Float2(sw, sh));
                int mapLayer = LayerMask.NameToLayer("Map");
                LayerMask mask = LayerMask.Everything;
                if (mapLayer >= 0) { mask = LayerMask.Nothing; mask.SetLayer(mapLayer); }
                if (Physics.Raycast(ray.Origin, ray.Direction, out RaycastHit hit, 1000f, mask))
                {
                    Float3 pos = hit.Point;
                    Unit unit = self.GetParent<Unit>();
                    float maxDist = self.MaxDistance / 1000f;
                    if (maxDist > 0f && Float3.Distance(unit.Position, pos) > maxDist)
                    {
                        pos = unit.Position + Float3.Normalize(pos - unit.Position) * maxDist;
                    }
                    self.Current.Position = pos + new Float3(0f, 0.1f, 0f);
                }
            }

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

        private static Camera FindMainCamera()
        {
            var go = SceneFindHelper.Find("/Global/MainCamera")
                ?? SceneFindHelper.Find("MainCamera")
                ?? SceneFindHelper.Find("/Global/Main Camera")
                ?? SceneFindHelper.Find("Main Camera");
            return go != null && go.IsValid() ? go.GetComponent<Camera>() : null;
        }

        public static async ETTask<Float3> WaitPos(this SpellIndicatorComponent self, GameObject go, int radius, int maxDistance)
        {
            self.Task = ETTask<Float3>.Create();

            int key = go.GetHashCode();
            if (!self.Cache.TryGetValue(key, out GameObject gameObject))
            {
                gameObject = go;
                var unitRoot = SceneFindHelper.Find("/Global/Unit");
                if (unitRoot != null && unitRoot.IsValid()) gameObject.Transform.SetParent(unitRoot.Transform, false);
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
