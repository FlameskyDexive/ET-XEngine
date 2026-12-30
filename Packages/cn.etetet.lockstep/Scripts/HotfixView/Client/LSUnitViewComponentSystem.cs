using XEngine.Runtime;
using XEngine.Vector;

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

            int playerIndex = 0;
            foreach (long playerId in room.PlayerIds)
            {
                playerIndex++;
                lsUnitComponent = lsUnitComponentRef;
                LSUnit lsUnit = lsUnitComponent.GetChild<LSUnit>(playerId);
                if (lsUnit == null)
                {
                    continue;
                }

                long unitId = lsUnit.Id;
                Float3 logicalPos = lsUnit.Position.ToVector();
                Quaternion logicalRot = lsUnit.Rotation.ToQuaternion();

                room = roomRef;
                ResourcesLoaderComponent loader = room.GetComponent<ResourcesLoaderComponent>();
                GameObject unitGo = await loader.LoadAssetAsync<GameObject>("Packages/cn.etetet.map/Bundles/Units/Mage.prefab");
                if (unitGo == null)
                {
                    unitGo = new GameObject($"LSUnit_P{playerIndex}_{playerId}");
                }
                else
                {
                    unitGo.Name = $"LSUnit_P{playerIndex}_{playerId}";
                }

                root = rootRef;
                GlobalComponent globalComponent = root.GetComponent<GlobalComponent>();
                if (globalComponent?.Unit != null && globalComponent.Unit.GameObject.IsValid())
                {
                    unitGo.Transform.SetParent(globalComponent.Unit, false);
                }

                unitGo.Transform.Position = LSViewTerrainHelper.WithGroundY(logicalPos);
                unitGo.Transform.Rotation = logicalRot;

                self = selfRef;
                if (self == null)
                {
                    EngineObject.Destroy(unitGo);
                    return;
                }

                LSUnitView lsUnitView = self.AddChildWithId<LSUnitView, GameObject>(unitId, unitGo);
                lsUnitView.Position = logicalPos;
                lsUnitView.Rotation = logicalRot;
                lsUnitView.AddComponent<LSAnimatorComponent>();
            }
        }
    }
}
