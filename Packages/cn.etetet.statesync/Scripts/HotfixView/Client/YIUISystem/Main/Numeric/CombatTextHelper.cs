using XEngine.Runtime;

namespace ET.Client
{
    public static class CombatTextHelper
    {
        private const long MinDisplayValue = 1;
        private const int CriticalDamageThresholdPercent = 15;

        public static void ShowHpChange(Scene scene, Unit unit, long oldHp, long newHp)
        {
            if (scene == null || unit == null || unit.IsDisposed)
            {
                return;
            }

            long delta = newHp - oldHp;
            if (delta == 0)
            {
                return;
            }

            CombatTextComponent combatTextComponent = GetOrCreateCombatTextComponent(scene);
            if (combatTextComponent == null)
            {
                return;
            }

            Transform goTrans = unit.GetComponent<GameObjectComponent>()?.Transform;
            var unitPos = (goTrans != null && goTrans.GameObject.IsValid()) ? goTrans.Position : unit.Position;
            Vector3 worldPos = new Vector3(unitPos.X, unitPos.Y + 2.45f, unitPos.Z);

            if (delta < 0)
            {
                long damageValue = -delta;
                if (damageValue < MinDisplayValue)
                {
                    return;
                }

                bool isCritical = IsCriticalDamage(unit, damageValue);
                combatTextComponent.Show(worldPos, $"-{FormatValue(damageValue)}",
                    isCritical ? new Color(1.0f, 0.88f, 0.12f, 1.0f) : new Color(1.0f, 0.25f, 0.15f, 1.0f),
                    isCritical ? 72 : 58,
                    isCritical);
                return;
            }

            long healValue = delta;

            combatTextComponent.Show(worldPos, $"+{FormatValue(healValue)}", new Color(0.2f, 1.0f, 0.35f, 1.0f), 48, false);
        }

        private static CombatTextComponent GetOrCreateCombatTextComponent(Scene scene)
        {
            CombatTextComponent component = scene.GetComponent<CombatTextComponent>();
            if (component != null)
            {
                return component;
            }

            return scene.AddComponent<CombatTextComponent>();
        }

        private static string FormatValue(long value)
        {
            if (value >= 1000000)
            {
                return $"{value / 1000000f:0.#}M";
            }

            if (value >= 1000)
            {
                return $"{value / 1000f:0.#}K";
            }

            return value.ToString();
        }

        private static bool IsCriticalDamage(Unit unit, long damageValue)
        {
            if (damageValue <= 0)
            {
                return false;
            }

            NumericComponent numericComponent = unit.NumericComponent;
            if (numericComponent == null)
            {
                return false;
            }

            long maxHp = numericComponent.GetAsLong(NumericType.MaxHP);
            if (maxHp <= 0)
            {
                return false;
            }

            return damageValue * 100 >= maxHp * CriticalDamageThresholdPercent;
        }
    }
}
