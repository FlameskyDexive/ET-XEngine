using System;
using XEngine.Runtime;

namespace YIUI.Luban.Editor
{
    public static class UnityTipsHelper
    {
        public static void CallBack(string content, Action okCallBack, Action cancelCallBack = null)
        {
            Debug.Log($"[Luban] {content}");
            try
            {
                okCallBack?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                throw;
            }
        }

        public static void Show(string content) => Debug.Log($"[Luban] {content}");
        public static void ShowError(string message) => Debug.LogError($"[Luban] {message}");
        public static void SelectLubanFolder(string packageName) => Debug.Log($"[Luban] Packages/{packageName}/Assets/Editor/Luban");
    }
}
