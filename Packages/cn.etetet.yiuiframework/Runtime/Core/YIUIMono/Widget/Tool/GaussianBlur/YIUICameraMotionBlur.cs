using XEngine.Runtime;

namespace YIUIFramework
{
    /// <summary>
    /// 运动模糊特效（保留序列化的组件参数，渲染由 XEngine PostProcess 接管）。
    /// </summary>
    [RequireComponent(typeof(Camera))]
    [AddComponentMenu("YIUIFramework/Widget/运动模糊特效 【YIUICameraMotionBlur】")]
    public class YIUICameraMotionBlur : MonoBehaviour
    {
        [Range(0.0f, 0.9f)]
        public float blurAmount = 0.5f;

        public override void Start() { }
        public override void OnDisable() { }
    }
}
