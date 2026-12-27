using System;
using XEngine.Runtime;

namespace ET.Client
{
    [EnableClass]
    public class MoveToGameObject: MonoBehaviour
    {
        public Transform Target;
        public float Speed;
        
        public override void Update()
        {
            if (Target == null) return;
            Float3 dir = Target.Position - Transform.Position;
            float dist = Float3.Length(dir);
            float step = Speed * Time.DeltaTime;
            Transform.Position = dist <= step || dist < 1e-5f ? Target.Position : Transform.Position + (dir / dist) * step;
            if (dist > 1e-5f) Transform.Rotation = Quaternion.LookRotationSafe(dir / dist, Maths.Up());
        }
    }
}