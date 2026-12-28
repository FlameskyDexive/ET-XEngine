using XEngine.Runtime;
using XEngine.Vector;

namespace ET.Client
{
    public static class GameObjectPosHelper
    {
        public static void OnTerrain(Transform transform)
        {
            if (transform == null)
            {
                return;
            }

            LayerMask layerMask = LayerMask.Everything;
            int mapLayer = LayerMask.NameToLayer("Map");
            if (mapLayer >= 0)
            {
                layerMask = LayerMask.Nothing;
                layerMask.SetLayer(mapLayer);
            }

            Float3 origin = new Float3(transform.Position.X, transform.Position.Y + 100f, transform.Position.Z);
            if (Physics.Raycast(origin, new Float3(0f, -1f, 0f), out RaycastHit hit, 200f, layerMask))
            {
                transform.Position = hit.Point;
            }
        }
    }
}
