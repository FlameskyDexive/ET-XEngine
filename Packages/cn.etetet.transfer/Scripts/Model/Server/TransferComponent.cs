using XEngine.Vector;

namespace ET.Server
{
    [ComponentOf(typeof(Unit))]
    public class TransferComponent: Entity, IAwake, IDestroy
    {
        public Float3 FromPos;
    }
}