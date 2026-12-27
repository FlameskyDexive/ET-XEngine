using System;
using System.Threading;
using XEngine.Async;
using XEngine.Runtime;

namespace YIUIFramework
{
    [LabelText("GameObject的显隐")]
    [AddComponentMenu("YIUIBind/Data/显隐 【Active】 UIDataBindActive")]
    public sealed class UIDataBindActive : UIDataBindBool
    {
        [SerializeField]
        [LabelText("过度类型")]
        private UITransitionModeEnum m_TransitionMode = UITransitionModeEnum.Instant;

        [SerializeField]
        [LabelText("过度时间")]
        [HideIf("m_TransitionMode", UITransitionModeEnum.Instant)]
        private float m_TransitionTime = 0.5f;

        private CanvasGroup m_CanvasGroup;
        private CancellationTokenSource m_Cts;

        protected override void OnValueChanged()
        {
            if (GameObject == null) return;
            var result = GetResult();

            if (m_TransitionMode == UITransitionModeEnum.Instant || !UIOperationHelper.IsPlaying())
            {
                CancelFade();
                GameObject.SetActive(result);
                return;
            }

            if (m_CanvasGroup == null)
            {
                m_CanvasGroup = GameObject.GetOrAddComponent<CanvasGroup>();
            }

            if (m_CanvasGroup == null)
            {
                GameObject.SetActive(result);
                return;
            }

            CancelFade();
            switch (m_TransitionMode)
            {
                case UITransitionModeEnum.Fade:
                    if (result)
                    {
                        GameObject.SetActive(true);
                        StartFade(m_CanvasGroup, 1.0f, true);
                    }
                    else
                    {
                        StartFade(m_CanvasGroup, 0.0f, false);
                    }
                    break;
                case UITransitionModeEnum.FadeIn:
                    if (result)
                    {
                        GameObject.SetActive(true);
                        m_CanvasGroup.Alpha = 0f;
                        StartFade(m_CanvasGroup, 1.0f, true);
                    }
                    else
                    {
                        GameObject.SetActive(false);
                    }
                    break;
                case UITransitionModeEnum.FadeOut:
                    if (result)
                    {
                        m_CanvasGroup.Alpha = 1f;
                        GameObject.SetActive(true);
                    }
                    else
                    {
                        m_CanvasGroup.Alpha = 1f;
                        StartFade(m_CanvasGroup, 0.0f, false);
                    }
                    break;
                default:
                    GameObject.SetActive(result);
                    Debug.LogError($"不支持的功能 {m_TransitionMode}");
                    break;
            }
        }

        private void StartFade(CanvasGroup group, float alphaTarget, bool activeTarget)
        {
            m_Cts = new CancellationTokenSource();
            TransitionFadeAsync(group, alphaTarget, activeTarget, m_Cts.Token).Forget();
        }

        private async XTaskVoid TransitionFadeAsync(CanvasGroup group, float alphaTarget, bool activeTarget, CancellationToken ct)
        {
            var leftTime = m_TransitionTime;
            var alphaStart = group.Alpha;
            while (leftTime > 0.0f && !ct.IsCancellationRequested)
            {
                await XTask.Yield(FrameTiming.Update);
                if (ct.IsCancellationRequested || group == null) return;
                leftTime -= Time.DeltaTime;
                group.Alpha = Maths.Lerp(alphaStart, alphaTarget, m_TransitionTime > 0f ? 1.0f - (leftTime / m_TransitionTime) : 1.0f);
            }

            if (!ct.IsCancellationRequested && group != null)
            {
                group.GameObject.SetActive(activeTarget);
            }
        }

        private void CancelFade()
        {
            if (m_Cts != null)
            {
                m_Cts.Cancel();
                m_Cts.Dispose();
                m_Cts = null;
            }
        }
    }
}
