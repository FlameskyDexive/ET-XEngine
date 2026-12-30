using XEngine.Runtime;
using XEngine.Terrain;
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

            Float3 pos = transform.Position;

            // Prefer direct heightmap sampling on active XEngine TerrainComponent:
            // O(1), exact bilinear surface height, and never snaps units up onto overhanging cliff rock meshes.
            var terrains = TerrainComponent.ActiveTerrains;
            for (int i = 0; i < terrains.Count; i++)
            {
                TerrainComponent terrain = terrains[i];
                if (terrain == null || terrain.Data.Res == null)
                {
                    continue;
                }

                Float2 uv = terrain.WorldToUv(pos);
                if (uv.X >= 0f && uv.X <= 1f && uv.Y >= 0f && uv.Y <= 1f)
                {
                    float groundY = terrain.SampleHeight(pos);
                    transform.Position = new Float3(pos.X, groundY, pos.Z);
                    return;
                }
            }

            // Fallback to Map-layer raycast for non-heightmap geometry (never raycast against LayerMask.Everything).
            int mapLayer = LayerMask.NameToLayer("Map");
            if (mapLayer < 0)
            {
                return;
            }

            LayerMask layerMask = LayerMask.Nothing;
            layerMask.SetLayer(mapLayer);
            Float3 origin = new Float3(pos.X, pos.Y + 100f, pos.Z);
            if (Physics.Raycast(origin, Float3.Normalize(new Float3(1e-4f, -1f, 0f)), out RaycastHit hit, 200f, layerMask))
            {
                transform.Position = new Float3(pos.X, hit.Point.Y, pos.Z);
            }
        }
    }
}
