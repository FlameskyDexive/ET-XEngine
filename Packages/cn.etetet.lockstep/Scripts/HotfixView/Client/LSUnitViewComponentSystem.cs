using XEngine.Runtime;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSUnitViewComponent))]
    public static partial class LSUnitViewComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSUnitViewComponent self)
        {
        }

        [EntitySystem]
        private static void Destroy(this LSUnitViewComponent self)
        {
        }

        public static async ETTask InitAsync(this LSUnitViewComponent self)
        {
            EntityRef<LSUnitViewComponent> selfRef = self;
            Room room = self.Room();
            EntityRef<Room> roomRef = room;
            LSUnitComponent lsUnitComponent = room.LSWorld.GetComponent<LSUnitComponent>();
            EntityRef<LSUnitComponent> lsUnitComponentRef = lsUnitComponent;
            Scene root = self.Root();
            EntityRef<Scene> rootRef = root;
            foreach (long playerId in room.PlayerIds)
            {
                lsUnitComponent = lsUnitComponentRef;
                LSUnit lsUnit = lsUnitComponent.GetChild<LSUnit>(playerId);
                long unitId = lsUnit.Id;
                var initPos = lsUnit.Position.ToVector();

                room = roomRef;
                ResourcesLoaderComponent loader = room.GetComponent<ResourcesLoaderComponent>();
                GameObject unitGo = await loader.LoadAssetAsync<GameObject>("Packages/cn.etetet.map/Bundles/Units/Mage.prefab");
                if (unitGo == null)
                {
                    unitGo = new GameObject($"LSUnit_{playerId}");
                }

                root = rootRef;
                GlobalComponent globalComponent = root.GetComponent<GlobalComponent>();
                if (globalComponent?.Unit != null)
                {
                    unitGo.Transform.SetParent(globalComponent.Unit, false);
                }

                unitGo.Transform.Position = initPos;

                self = selfRef;
                LSUnitView lsUnitView = self.AddChildWithId<LSUnitView, GameObject>(unitId, unitGo);
                lsUnitView.AddComponent<LSAnimatorComponent>();
            }
        }
    }
}
