using XEngine.Vector;

namespace ET.Server
{
    public class BTTurnToUnitHandler: ABTHandler<BTTurnToUnit>
    {
        protected override int Run(BTTurnToUnit node, BTEnv env)
        {
            Unit caster = env.GetEntity<Unit>(node.Caster);
            Unit target = env.GetEntity<Unit>(node.Target);
            Buff buff = env.GetEntity<Buff>(node.Buff);

            Float3 v = target.Position - caster.Position;
            v.Y = 0;
            Quaternion to = Quaternion.LookRotation(v, Maths.Up());
            caster.Turn(to, 100);
            
            return 0;
        }
    }
}