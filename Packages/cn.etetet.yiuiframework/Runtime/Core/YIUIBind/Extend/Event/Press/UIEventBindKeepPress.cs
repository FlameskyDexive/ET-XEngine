using System;
using System.Collections.Generic;
using ET;
using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Vector;

namespace YIUIFramework
{
    /// <summary>
    /// 持续长按事件绑定（适配 XEngine.Runtime.UI）。
    /// </summary>
    [LabelText("长按<obj>")]
    [AddComponentMenu("YIUIBind/Event/持续长按 【Press】 UIEventBindKeepPress")]
    public class UIEventBindKeepPress : UIEventBind, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField]
        [LabelText("长按回调间隔时间")]
        private float m_PressTime = 0.5f;

        [SerializeField]
        [LabelText("按钮范围内长按才有效")]
        private bool m_SkipExit = true;

        [SerializeField]
        [LabelText("有效范围")]
        private Float2 m_EffectiveRange = new(50, 50);

        [SerializeField]
        [LabelText("可选组件")]
        private Selectable m_Selectable;

        protected override bool IsTaskEvent => false;

        [NonSerialized]
        private readonly List<EUIEventParamType> m_FilterParamType = new() { EUIEventParamType.Object };

        protected override List<EUIEventParamType> GetFilterParamType => this.m_FilterParamType;

        private bool m_PointerDown;
        private Float2 m_LastPos;
        private PointerEventData m_PointerEventData;

        public override void Start()
        {
            base.Start();
            this.m_Selectable ??= this.GetComponent<Selectable>();
        }

        public override void OnDisable()
        {
            this.RemoveCountDown();
            base.OnDisable();
        }

        public override void OnDispose()
        {
            this.RemoveCountDown();
            base.OnDispose();
        }

        protected virtual void OnUIEvent()
        {
            this.m_UIEvent?.Invoke(this.m_PointerEventData as object);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            this.m_PointerDown = true;
            this.m_LastPos = eventData.Position;
            this.m_PointerEventData = eventData;

            if (this.m_PressTime <= 0f)
            {
                this.m_PointerDown = false;
                this.PressEnd(0, 0, 0);
                return;
            }

            ET.EventSystem.Instance?.YIUIInvokeEntitySyncSafety(
                YIUISingletonHelper.YIUIMgr,
                new YIUIInvokeEntity_CountDownAdd { TimerCallback = this.PressEnd, TotalTime = 0, Interval = this.m_PressTime });
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            this.RemoveCountDown();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (this.m_SkipExit)
            {
                this.RemoveCountDown();
            }
        }

        private void RemoveCountDown()
        {
            if (this.m_PointerDown)
            {
                ET.EventSystem.Instance?.YIUIInvokeEntitySyncSafety(
                    YIUISingletonHelper.YIUIMgr,
                    new YIUIInvokeEntity_CountDownRemove { TimerCallback = this.PressEnd });
            }

            this.m_PointerEventData = null;
            this.m_PointerDown = false;
        }

        private void PressEnd(double residuetime, double elapsetime, double totaltime)
        {
            if (this.m_Selectable != null && !this.m_Selectable.Interactable)
            {
                return;
            }

            if (this.m_PointerEventData != null)
            {
                Float2 cur = this.m_PointerEventData.Position;
                if (Maths.Abs(this.m_LastPos.X - cur.X) > this.m_EffectiveRange.X ||
                    Maths.Abs(this.m_LastPos.Y - cur.Y) > this.m_EffectiveRange.Y)
                {
                    return;
                }
            }

            try
            {
                this.OnUIEvent();
            }
            catch (Exception e)
            {
                Logger.LogError(e);
                throw;
            }
        }
    }
}
