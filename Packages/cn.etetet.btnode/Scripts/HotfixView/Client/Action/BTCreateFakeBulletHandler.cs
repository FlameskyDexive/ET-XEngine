using XEngine.Runtime;

namespace ET.Client
{
    public class BTCreateFakeBulletHandler: ABTHandler<BTCreateFakeBullet>
    {
        protected override int Run(BTCreateFakeBullet node, BTEnv env)
        {
            Unit caster = env.GetEntity<Unit>(node.Caster);
            Unit target = env.GetEntity<Unit>(node.Target);

            GameObject targetGameObject = target.GetComponent<GameObjectComponent>().GameObject;
            Transform targetTransform = targetGameObject.GetComponent<BindPointComponent>().GetBindPoints()[node.TargetBindPoint];
            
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
            GameObject effect = EffectUnitHelper.Create(caster, casterBindPoint, go, true, duration);
            await MoveToTarget(caster.Root(), effect.Transform, target, node);;
        }
        
        private static async ETTask MoveToTarget(Scene root, Transform gameObject, Transform bindPoint, BTCreateFakeBullet node)
        {
            TimerComponent timerComponent = root.TimerComponent;
            float startTime = Time.TimeSinceStartup;
            while (Time.TimeSinceStartup - startTime < node.Duration)
            {
                Float3 v = bindPoint.Position - gameObject.Position;
                float dist = Float3.Length(v);
                if (dist < 0.3f)
                {
                    break;
                }

                Float3 dir = v / dist;
                gameObject.Position += dir * (node.Speed / 1000f * Time.DeltaTime);
                gameObject.Rotation = Quaternion.LookRotationSafe(dir, Maths.Up());
                
                await timerComponent.WaitAsync(1);
            }
            XEngine.Runtime.EngineObject.Destroy(gameObject.GameObject);
        }
    }
}
