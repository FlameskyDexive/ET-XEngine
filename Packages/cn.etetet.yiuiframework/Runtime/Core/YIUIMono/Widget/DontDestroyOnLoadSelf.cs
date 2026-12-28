using XEngine.Runtime;

namespace YIUIFramework
{
    [AddComponentMenu("YIUIFramework/Widget/跨场景不摧毁 【DontDestroyOnLoadSelf】")]
    public class DontDestroyOnLoadSelf : MonoBehaviour
    {
        public override void OnAddedToScene()
        {
            XEngine.Runtime.Resources.Scene.DontDestroyOnLoad(GameObject);
        }
    }
}
