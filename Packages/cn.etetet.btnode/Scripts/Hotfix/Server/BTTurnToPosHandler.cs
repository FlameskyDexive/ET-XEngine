using XEngine.Vector;

namespace ET.Server
{
    public class BTTurnToPosHandler: ABTHandler<BTTurnToPos>
    {
        protected override int Run(BTTurnToPos node, BTEnv env)
        {
            Unit caster = env.GetEntity<Unit>(node.Caster);
            Float3 pos = env.GetStruct<Float3>(node.Pos);

            Float3 v = pos - caster.Position;
            v.Y = 0;
            Quaternion to = Quaternion.LookRotation(v, Maths.Up());
            caster.Turn(to, 100);
            
            return 0;
        }
    }
}