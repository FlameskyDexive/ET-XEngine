using System;
using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    /// <summary>
    /// 原生 XEngine 输入映射包装（替代 Unity InputSystem 生成类）。
    /// </summary>
    [EnableClass]
    public sealed class InputSystem : IDisposable
    {
        public PlayerActions Player { get; }

        public InputSystem()
        {
            Player = new PlayerActions();
        }

        public void Enable() => Player.Enable();
        public void Disable() => Player.Disable();
        public void Dispose() => Player.Disable();

        [EnableClass]
        public sealed class PlayerActions
        {
            public bool Enabled { get; private set; }

            public readonly InputActionState Move = new();
            public readonly InputActionState Look = new();
            public readonly InputActionState Jump = new();
            public readonly InputActionState SelectTarget = new();
            public readonly InputActionState ChangeTarget = new();
            public readonly InputActionState Spell = new();
            public readonly InputActionState PetAttack = new();

            public void Enable() => Enabled = true;
            public void Disable() => Enabled = false;
        }

        [EnableClass]
        public sealed class InputActionState
        {
            public struct CallbackContext
            {
                public Float2 Vector2Value;
                public T ReadValue<T>() where T : struct
                {
                    if (typeof(T) == typeof(Float2))
                        return (T)(object)Vector2Value;
                    return default;
                }
            }

            public event Action<CallbackContext> started;
            public event Action<CallbackContext> performed;
            public event Action<CallbackContext> canceled;

            private bool m_Pressed;
            private Float2 m_Value;

            public bool IsPressed() => m_Pressed;
            public T ReadValue<T>() where T : struct
            {
                if (typeof(T) == typeof(Float2))
                    return (T)(object)m_Value;
                return default;
            }

            public void UpdateDigital(bool pressed)
            {
                if (pressed && !m_Pressed)
                {
                    m_Pressed = true;
                    started?.Invoke(default);
                }
                else if (!pressed && m_Pressed)
                {
                    m_Pressed = false;
                    canceled?.Invoke(default);
                }
            }

            public void UpdateVector2(Float2 value)
            {
                bool active = Float2.LengthSquared(value) > 0.0001f;
                m_Value = value;
                m_Pressed = active;
                if (active)
                {
                    performed?.Invoke(new CallbackContext { Vector2Value = value });
                }
            }
        }
    }
}
