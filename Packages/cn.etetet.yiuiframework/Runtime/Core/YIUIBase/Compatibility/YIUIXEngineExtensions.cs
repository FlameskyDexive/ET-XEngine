using System.Collections.Generic;
using System.Linq;
using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    public static class YIUIXEngineExtensions
    {
        public static void SetActive(this GameObject go, bool active)
        {
            if (go != null) go.Enabled = active;
        }

        public static Transform GetChild(this RectTransform rt, int index) => rt.Transform.GetChild(index);
        public static void SetParent(this RectTransform rt, Transform parent, bool worldPositionStays = true) => rt.Transform.SetParent(parent, worldPositionStays);
        public static void SetParent(this RectTransform rt, RectTransform parent, bool worldPositionStays = true) => rt.Transform.SetParent(parent?.Transform, worldPositionStays);
        public static void SetSiblingIndex(this RectTransform rt, int index) => rt.GameObject.SetSiblingIndex(index);
        public static int GetSiblingIndex(this RectTransform rt) => rt.GameObject.GetSiblingIndex() ?? 0;
        public static void SetAsFirstSibling(this RectTransform rt) => rt.GameObject.SetSiblingIndex(0);
        public static void SetAsLastSibling(this RectTransform rt) => rt.GameObject.SetSiblingIndex(rt.GameObject.Parent != null ? rt.GameObject.Parent.ChildCount - 1 : 0);

        public static T[] GetComponents<T>(this Transform tr) where T : MonoBehaviour => tr.GameObject.GetComponents<T>().ToArray();
        public static T[] GetComponentsInChildren<T>(this Transform tr, bool includeInactive = false) where T : MonoBehaviour => tr.GameObject.GetComponentsInChildren<T>(includeInactive).ToArray();
        public static void GetComponentsInChildren<T>(this Transform tr, bool includeInactive, List<T> results) where T : MonoBehaviour
        {
            results.Clear();
            var arr = tr.GameObject.GetComponentsInChildren<T>(includeInactive);
            if (arr != null) results.AddRange(arr);
        }
        public static T GetComponent<T>(this Transform tr) where T : MonoBehaviour => tr.GameObject.GetComponent<T>();
        public static T GetComponentInParent<T>(this Transform tr, bool includeInactive = false) where T : MonoBehaviour => tr.GameObject.GetComponentInParent<T>();
        public static bool TryGetComponent<T>(this Transform tr, out T component) where T : MonoBehaviour
        {
            component = tr.GameObject.GetComponent<T>();
            return component != null;
        }
        public static bool TryGetComponent<T>(this GameObject go, out T component) where T : MonoBehaviour
        {
            component = go.GetComponent<T>();
            return component != null;
        }
        public static bool TryGetComponent<T>(this MonoBehaviour mb, out T component) where T : MonoBehaviour
        {
            component = mb.GameObject.GetComponent<T>();
            return component != null;
        }

        public static float GetPreferredWidth(this RectTransform rt)
        {
            if (rt == null) return 0f;
            if (rt.GameObject?.GetComponent<UIBehaviour>() is ILayoutElementHost el && el.PreferredWidth >= 0f)
                return el.PreferredWidth;
            return rt.SizeDelta.X;
        }
        public static float GetPreferredHeight(this RectTransform rt)
        {
            if (rt == null) return 0f;
            if (rt.GameObject?.GetComponent<UIBehaviour>() is ILayoutElementHost el && el.PreferredHeight >= 0f)
                return el.PreferredHeight;
            return rt.SizeDelta.Y;
        }
    }
}
