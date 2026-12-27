using System.Collections.Generic;
using XEngine.Vector;

namespace ET.Server
{
    public class BTTargetSelectorPositionHandler : ABTHandler<TargetSelectorPosition>
    {
        protected override int Run(TargetSelectorPosition node, BTEnv env)
        {
            Buff buff = env.GetEntity<Buff>(node.Buff);
            Unit unit = buff.GetCaster();
            TargetComponent targetComponent = unit.GetComponent<TargetComponent>();

            Float3 pos = targetComponent.Position;
            
            if (Maths.Distance(pos, unit.Position) > node.MaxDistance)
            {
                pos = unit.Position + Maths.Normalize(pos - unit.Position) * node.MaxDistance;
            }
            targetComponent.Position = pos;
            
            buff.GetBuffData().GetComponent<SpellTargetComponent>().Position = pos;

            env.AddStruct(node.Pos, pos);
            return 0;
        }
    }
}