using XEngine.Runtime;

namespace YIUIFramework
{
    /// <summary>
    /// 高斯模糊特效（保留序列化的组件参数，渲染由 XEngine PostProcess/UIEffect 接管）。
    /// </summary>
    [ExecuteInEditMode]
    [RequireComponent(typeof(Camera))]
    [AddComponentMenu("YIUIFramework/Widget/高斯模糊特效 【YIUICameraGaussianBlur】")]
    public class YIUICameraGaussianBlur : MonoBehaviour
    {
        [Range(0, 4)]
        public int iterations = 3;

        [Range(0.2f, 3.0f)]
        public float blurSpread = 0.6f;

        [Range(1, 8)]
        public int downSample = 2;

        public override void Start() { }
    }
}
