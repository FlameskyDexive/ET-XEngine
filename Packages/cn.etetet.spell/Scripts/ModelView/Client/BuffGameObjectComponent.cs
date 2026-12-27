using System.Collections.Generic;
using XEngine.Runtime;

namespace ET.Client
{
    [ComponentOf(typeof(Buff))]
    public class BuffGameObjectComponent: Entity, IAwake, IDestroy
    {
        public List<GameObject> GameObjects { get; set; } = new();
    }
}