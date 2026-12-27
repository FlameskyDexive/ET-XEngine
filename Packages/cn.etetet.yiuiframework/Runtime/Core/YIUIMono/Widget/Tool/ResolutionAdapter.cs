using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    /// <summary>
    /// 自适应不同分辨率（由 XEngine GameCanvas/CanvasScaler 接管）。
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))]
    [ExecuteInEditMode]
    [AddComponentMenu("YIUIFramework/Widget/自适应不同分辨率 【ResolutionAdapter】")]
    public class ResolutionAdapter : MonoBehaviour
    {
        public override void Start() { }
    }
}
