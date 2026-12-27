using XEngine.Runtime;

namespace ET
{
    public static class UnityTipsHelper
    {
        public static void Show(string message) => Debug.Log($"[ETPackage] {message}");
        public static void ShowWarning(string message) => Debug.LogWarning($"[ETPackage] {message}");
        public static void ShowError(string message) => Debug.LogError($"[ETPackage] {message}");
    }
}
