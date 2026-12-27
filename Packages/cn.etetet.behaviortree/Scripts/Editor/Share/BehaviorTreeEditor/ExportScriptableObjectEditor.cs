using XEngine.Editor;
using XEngine.Runtime;

namespace ET
{
    public static class ExportScriptableObjectEditor
    {
        [MenuItem("ET/BehaviorTree/Export All BT Assets")]
        public static void ExportAll()
        {
            Debug.Log("[ExportScriptableObjectEditor] BT assets are stored natively as XEngine Echo .asset under Packages/cn.etetet.statesync/Assets/BT/.");
        }
    }
}
