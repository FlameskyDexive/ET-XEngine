using XEngine.Runtime;

namespace YIUIFramework
{
    public static class UnityObjectExtensions
    {
        public static void SafeDestroySelf(this EngineObject obj)
        {
            if (obj == null)
            {
                return;
            }

            EngineObject.Destroy(obj);
        }
    }
}
