using XEngine.CameraRig;
using XEngine.Vector;

namespace ET.Client
{
    [ComponentOf(typeof(Unit))]
    public class CinemachineComponent : Entity, IAwake
    {
        public CameraRigFreeLook FreeLook;
        public CameraRigVirtualCamera VirtualCamera;

        public Transform Follow { get; set; }
        public Transform Head { get; set; }
    }
}
