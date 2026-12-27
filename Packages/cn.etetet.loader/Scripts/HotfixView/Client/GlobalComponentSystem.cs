using XEngine.Runtime;

namespace ET.Client
{
    [EntitySystemOf(typeof(GlobalComponent))]
    public static partial class GlobalComponentSystem
    {
        [EntitySystem]
        private static void Awake(this GlobalComponent self)
        {
            self.Global = SceneFindHelper.Find("Global")?.Transform;
            self.Unit = SceneFindHelper.Find("Global/Unit")?.Transform;
            self.GlobalConfig = GameResources.Load<GlobalConfig>("GlobalConfig");
        }
    }
}
