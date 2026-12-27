using XEngine.Runtime;

namespace YIUIFramework
{
    public static class UnityObjectExtensions
    {
        public static void SafeDestroySelf(this Object obj)
        {
            if (obj == null) return;

            #if XENGINE_EDITOR
            if (!Application.isPlaying)
                Object.DestroyImmediate(obj);
            else
                Object.Destroy(obj);
            #else
            Object.Destroy(obj);
            #endif
        }
    }
}
