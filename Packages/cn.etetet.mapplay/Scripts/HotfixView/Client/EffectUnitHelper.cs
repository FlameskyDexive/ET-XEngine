using System;
using XEngine.Async;
using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    public static class EffectUnitHelper
    {
        public static GameObject Create(Unit unit, BindPoint bindPoint, GameObject gameObject, bool worldPositionStays, int duration)
        {
            GameObjectComponent gameObjectComponent = unit.GetComponent<GameObjectComponent>();
            BindPointComponent bindPointComponent = gameObjectComponent.GameObject?.GetComponent<BindPointComponent>();
            Transform bindPointTransform = null;
            if (bindPointComponent != null)
            {
                bindPointComponent.GetBindPoints().TryGetValue(bindPoint, out bindPointTransform);
            }

            GameObject effect = gameObject;
            if (effect != null && bindPointTransform != null)
            {
                if (worldPositionStays)
                {
                    effect.Transform.Position = bindPointTransform.Position;
                    effect.Transform.Rotation = gameObjectComponent.GameObject.Transform.Rotation;
                }
                else
                {
                    effect.Transform.SetParent(bindPointTransform, false);
                }
            }

            if (effect != null && duration > 0)
            {
                DestroyAfterDelayAsync(effect, duration).Forget();
            }

            return effect;
        }

        public static GameObject Create(GameObject gameObject, Float3 pos, Quaternion quaternion, int duration)
        {
            if (gameObject != null)
            {
                gameObject.Transform.Position = pos;
                gameObject.Transform.Rotation = quaternion;
                var unitRoot = SceneFindHelper.Find("/Global/Unit");
                if (unitRoot != null) gameObject.Transform.SetParent(unitRoot.Transform);
                if (duration > 0)
                {
                    DestroyAfterDelayAsync(gameObject, duration).Forget();
                }
            }

            return gameObject;
        }

        private static async XTaskVoid DestroyAfterDelayAsync(GameObject target, int durationMs)
        {
            await XTask.Delay(TimeSpan.FromMilliseconds(durationMs));
            if (target != null && !target.IsDisposed)
            {
                EngineObject.Destroy(target);
            }
        }
    }
}
