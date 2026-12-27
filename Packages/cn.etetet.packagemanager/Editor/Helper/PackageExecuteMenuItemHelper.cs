using XEngine.Runtime;

namespace ET
{
    public static class PackageExecuteMenuItemHelper
    {
        public static void Execute(string menuPath)
        {
            Debug.Log($"[ETPackage] Menu item requested: {menuPath}");
        }
    }
}
