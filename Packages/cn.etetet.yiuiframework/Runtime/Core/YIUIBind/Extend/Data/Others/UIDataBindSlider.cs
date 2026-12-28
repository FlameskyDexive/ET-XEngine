using System;
using XEngine.Runtime;
using XEngine.Runtime;
using XEngine.Runtime.UI;

namespace YIUIFramework
{
    [LabelText("滑动动画")]
    internal enum ETweenType
    {
        [LabelText("只增加")]
        IncreaseOnly,

        [LabelText("只减少")]
        DecreaseOnly,

        [LabelText("可双向增减")]
        DoubleWay,
    }

    [Serializable]
    [LabelText("滑块")]
    [RequireComponent(typeof(Slider))]
    [AddComponentMenu("YIUIBind/Data/滑块 【Slider】 UIDataBindSlider")]
    public class UIDataBindSlider : UIDataBindSelectBase
    {
        [ReadOnly]
        [Required("必须有此组件")]
        [SerializeField]
        [LabelText("滑块")]
        private Slider m_Slider;

        [InfoBox(">0时 则设置值时会以动画的形式慢慢变化 需要运行时")]
        [SerializeField]
        [LabelText("滑动动画速度")]
        #if XENGINE_EDITOR
        [OnValueChanged("OnTweenSpeedValueChanged")]
        #endif
        private float m_TweenSpeed = 0.0f;

        [SerializeField]
        [ShowIf("ShowIfTweenType")]
        private ETweenType m_TweenType = ETweenType.DoubleWay;

        private bool ShowIfTweenType()
        {
            return m_TweenSpeed > 0.0f;
        }

        private float m_TargetValue;
        private bool  m_PlayingTween = false;

        protected override int Mask()
        {
            return 1 << (int)EUIBindDataType.Float;
        }

        protected override int SelectMax()
        {
            return 1;
        }

        protected override void OnRefreshData()
        {
            base.OnRefreshData();
            m_Slider ??= GetComponent<Slider>();
            if (m_Slider == null) return;

            var dataValue = GetFirstValue<float>();
            m_TargetValue  = dataValue;
            m_Slider.Value = dataValue;
            m_PlayingTween = false;
        }

        protected override void OnValueChanged()
        {
            if (m_Slider == null) return;

            var dataValue = GetFirstValue<float>();
            if (m_TweenSpeed > 0.0f && Application.IsPlaying)
            {
                m_TargetValue  = dataValue;
                m_PlayingTween = true;
            }
            else
            {
                m_TargetValue  = dataValue;
                m_Slider.Value = dataValue;
                m_PlayingTween = false;
            }
        }

        #if XENGINE_EDITOR
        private void OnTweenSpeedValueChanged()
        {
            //如果突然吧动画速度改为0
            //且当前正在动画中 那么会错误 虽然只有editor才会出现
            //这里还是处理
            if (m_TweenSpeed <= 0)
            {
                if (!(Maths.Abs(m_Slider.Value - m_TargetValue) < 1e-5f))
                {
                    m_Slider.Value = m_TargetValue;
                }
            }
        }
        #endif

        public override void Update()
        {
            if (m_PlayingTween &&
                m_TweenSpeed > 0.0f &&
                !(Maths.Abs(m_Slider.Value - m_TargetValue) < 1e-5f))
            {
                switch (m_TweenType)
                {
                    case ETweenType.IncreaseOnly:
                        UpdateIncreaseOnly();
                        break;
                    case ETweenType.DecreaseOnly:
                        UpdateDecreaseOnly();
                        break;
                    case ETweenType.DoubleWay:
                        UpdateDoubleWay();
                        break;
                }
            }
        }

        private void UpdateIncreaseOnly()
        {
            if (m_TargetValue > m_Slider.Value)
            {
                UpdateDoubleWay();
                return;
            }

            var movement = m_TweenSpeed * Time.DeltaTime;
            var newValue = m_Slider.Value + movement;
            if (newValue >= m_Slider.MaxValue)
            {
                m_Slider.Value = m_Slider.MinValue;
            }
            else
            {
                m_Slider.Value = newValue;
            }
        }

        private void UpdateDecreaseOnly()
        {
            if (m_TargetValue < m_Slider.Value)
            {
                UpdateDoubleWay();
                return;
            }

            var movement = m_TweenSpeed * Time.DeltaTime;
            var newValue = m_Slider.Value - movement;
            if (newValue <= m_Slider.MinValue)
            {
                m_Slider.Value = m_Slider.MaxValue;
            }
            else
            {
                m_Slider.Value = newValue;
            }
        }

        private void UpdateDoubleWay()
        {
            var offset   = m_TargetValue - m_Slider.Value;
            var movement = m_TweenSpeed * Time.DeltaTime;
            if (movement > Maths.Abs(offset))
            {
                m_Slider.Value = m_TargetValue;
                m_PlayingTween = false;
            }
            else
            {
                if (offset > 0.0f)
                {
                    m_Slider.Value += movement;
                }
                else
                {
                    m_Slider.Value -= movement;
                }
            }
        }
    }
}
