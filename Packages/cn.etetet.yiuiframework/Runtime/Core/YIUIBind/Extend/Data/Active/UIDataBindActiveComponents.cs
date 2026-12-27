using System;
using System.Collections.Generic;
using System.Threading;
using XEngine.Async;
using XEngine.Runtime;

namespace YIUIFramework
{
    [LabelText("任意集合的Component的显隐")]
    [AddComponentMenu("YIUIBind/Data/显隐 【ActiveComponents】 UIDataBindActiveComponents")]
    public sealed class UIDataBindActiveComponents : UIDataBindBool
    {
        [SerializeField]
        [LabelText("控制的目标")]
        [Required("必须有此组件")]
        private List<MonoBehaviour> m_Targets = new();

        [SerializeField]
        [LabelText("过度类型")]
        private UITransitionModeEnum m_TransitionMode = UITransitionModeEnum.Instant;

        [SerializeField]
        [LabelText("过度时间")]
        [ShowIf("m_TransitionMode", UITransitionModeEnum.Fade)]
        private float m_TransitionTime = 0.1f;

        private CancellationTokenSource m_Cts;

        protected override void OnValueChanged()
        {
            if (this.m_Targets == null)
            {
                return;
            }

            bool result = this.GetResult();
            this.CancelDelay();

            if (this.m_TransitionMode == UITransitionModeEnum.Instant || this.m_TransitionTime <= 0f)
            {
                this.SetEnabled(result);
            }
            else
            {
                this.m_Cts = new CancellationTokenSource();
                this.DelayApplyAsync(result, this.m_Cts.Token).Forget();
            }
        }

        private async XTaskVoid DelayApplyAsync(bool result, CancellationToken ct)
        {
            try
            {
                await XTask.Delay(TimeSpan.FromSeconds(this.m_TransitionTime), DelayType.DeltaTime, FrameTiming.Update, ct);
                if (!ct.IsCancellationRequested)
                {
                    this.SetEnabled(result);
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        private void SetEnabled(bool set)
        {
            if (this.m_Targets == null)
            {
                return;
            }

            for (int i = 0; i < this.m_Targets.Count; ++i)
            {
                if (this.m_Targets[i] != null)
                {
                    this.m_Targets[i].Enabled = set;
                }
            }
        }

        private void CancelDelay()
        {
            if (this.m_Cts != null)
            {
                this.m_Cts.Cancel();
                this.m_Cts.Dispose();
                this.m_Cts = null;
            }
        }

        public override void OnDispose()
        {
            this.CancelDelay();
            base.OnDispose();
        }
    }
}
