using System.Collections.Generic;
using XEngine.Vector;

namespace ET
{
    [ComponentOf(typeof(BuffData))]
    public class SpellTargetComponent: Entity, IAwake
    {
        public List<long> Units { get; } = new();
        public Float3 Position { get; set; }
    }
}