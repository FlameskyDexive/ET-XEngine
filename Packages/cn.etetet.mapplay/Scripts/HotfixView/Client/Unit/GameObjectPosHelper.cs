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
                    float groundY = SampleFiniteHeight(terrain, pos);
                    if (float.IsFinite(groundY))
                    {
                        transform.Position = new Float3(pos.X, groundY, pos.Z);
                        return;
                    }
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
                if (float.IsFinite(hit.Point.Y))
                {
                    transform.Position = new Float3(pos.X, hit.Point.Y, pos.Z);
                }
            }
        }

        private static float SampleFiniteHeight(TerrainComponent terrain, Float3 pos)
        {
            // TerrainData bicubic Catmull-Rom divides by s1 = w2+w3 which is 0 when frac(u*N-0.5) == 0 (e.g. X=0 or Z=0 on odd-res centered terrains),
            // yielding NaN. Nudge slightly off exact texel centers whenever SampleHeight returns non-finite.
            float y = terrain.SampleHeight(pos);
            if (float.IsFinite(y)) return y;

            y = terrain.SampleHeight(new Float3(pos.X + 0.003f, pos.Y, pos.Z + 0.003f));
            if (float.IsFinite(y)) return y;

            y = terrain.SampleHeight(new Float3(pos.X - 0.003f, pos.Y, pos.Z - 0.003f));
            return y;
        }
    }
}
