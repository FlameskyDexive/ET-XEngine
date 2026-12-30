using XEngine.Async;
using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    public class BTCreateFakeBulletHandler: ABTHandler<BTCreateFakeBullet>
    {
        protected override int Run(BTCreateFakeBullet node, BTEnv env)
        {
            Unit caster = env.GetEntity<Unit>(node.Caster);
            Unit target = env.GetEntity<Unit>(node.Target);
            if (caster == null || target == null)
            {
                return 0;
            }

            GameObject targetGameObject = target.GetComponent<GameObjectComponent>()?.GameObject;
            if (targetGameObject == null || !targetGameObject.IsValid())
            {
                return 0;
            }

            Transform targetTransform = targetGameObject.Transform;
            BindPointComponent targetBp = targetGameObject.GetComponent<BindPointComponent>();
            if (targetBp != null && targetBp.TryGetBindPoint(node.TargetBindPoint, out Transform bpTransform))
            {
                targetTransform = bpTransform;
            }

            CreateEffectOnPosAsync(caster, targetTransform, node.EffectName, node.CasterBindPoint, node.Duration, node).Coroutine();
            return 0;
        }

        private static async ETTask CreateEffectOnPosAsync(
                Unit caster, Transform target, string effectName,
                BindPoint casterBindPoint, int duration, BTCreateFakeBullet node)
        {
            EntityRef<Unit> casterRef = caster;
            GameObject go = await caster.Scene().GetComponent<ResourcesLoaderComponent>().LoadAssetAsync<GameObject>(effectName);
            caster = casterRef;
            if (caster == null || go == null || !go.IsValid())
            {
                return;
            }

            GameObject effect = EffectUnitHelper.Create(caster, casterBindPoint, go, true, duration);
            if (effect == null || !effect.IsValid())
            {
                return;
            }

            MoveToTargetAsync(effect, target, node.Speed, node.Duration).Forget();
        }

        private static async XTaskVoid MoveToTargetAsync(GameObject effectGo, Transform bindPoint, int speedMilli, int durationMs)
        {
            float maxSec = durationMs > 0 ? durationMs / 1000f : 5f;
            float speed = speedMilli > 0 ? speedMilli / 1000f : 25f;
            float elapsed = 0f;

            bool hitTarget = false;
            while (elapsed < maxSec)
            {
                if (effectGo == null || !effectGo.IsValid() || bindPoint == null || bindPoint.GameObject == null || !bindPoint.GameObject.IsValid())
                {
                    break;
                }

                Float3 targetPos = bindPoint.Position;
                Float3 curPos = effectGo.Transform.Position;
                Float3 v = targetPos - curPos;
                float dist = Float3.Length(v);
                if (dist < 0.35f)
                {
                    hitTarget = true;
                    break;
                }

                float dt = Maths.Clamp(Time.DeltaTime, 0.001f, 0.05f);
                Float3 dir = v / dist;
                float step = Maths.Min(dist, speed * dt);
                effectGo.Transform.Position = curPos + dir * step;
                effectGo.Transform.Rotation = Quaternion.LookRotationSafe(dir, Maths.Up());

                elapsed += dt;
                await XTask.Yield();
            }

            if (hitTarget && effectGo != null && effectGo.IsValid())
            {
                // Brief impact hold so frost glow particles register on target impact before cleanup.
                await XTask.Delay(System.TimeSpan.FromMilliseconds(120));
            }

            if (effectGo != null && effectGo.IsValid())
            {
                EngineObject.Destroy(effectGo);
            }
        }
    }
}
