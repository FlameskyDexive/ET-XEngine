using XEngine.Runtime;

namespace YIUIFramework
{
    /// <summary>
    /// XEngine 原生 UI 粒子宿主组件（替代原版 Coffee.UIExtensions.UIParticle）。
    /// </summary>
    [AddComponentMenu("YIUIFramework/Effect/UIParticle")]
    public class UIParticle : MonoBehaviour
    {
        [SerializeField]
        [LabelText("缩放")]
        public float Scale = 100f;

        [SerializeField]
        [LabelText("自动缩放到UI")]
        public bool AutoScaling = true;

        [SerializeField]
        [LabelText("忽视时间缩放")]
        public bool IgnoreTimeScale = false;
    }
}
