using XEngine.Runtime;

namespace YIUIFramework
{
    [AddComponentMenu("YIUIFramework/Widget/跨场景不摧毁 【DontDestroyOnLoadSelf】")]
    public class DontDestroyOnLoadSelf : MonoBehaviour
    {
        private void Awake()
        {
            XEngine.Runtime.Resources.Scene.DontDestroyOnLoad(GameObject);
        }
    }
}
