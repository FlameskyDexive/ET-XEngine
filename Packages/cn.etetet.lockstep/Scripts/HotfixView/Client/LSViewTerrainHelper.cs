using XEngine.Terrain;
using XEngine.Vector;

namespace ET.Client
{
    /// <summary>
    /// Visual-only terrain grounding helper for Lockstep views.
    /// Never modifies deterministic TrueSync LSUnit.Position — only aligns rendered Transform.Position.Y.
    /// </summary>
    public static class LSViewTerrainHelper
    {
        public static Float3 WithGroundY(Float3 logicalPos)
        {
            var terrains = TerrainComponent.ActiveTerrains;
            for (int i = 0; i < terrains.Count; i++)
            {
                TerrainComponent terrain = terrains[i];
                if (terrain == null || terrain.Data.Res == null)
                {
                    continue;
                }

                Float2 uv = terrain.WorldToUv(logicalPos);
                if (uv.X >= 0f && uv.X <= 1f && uv.Y >= 0f && uv.Y <= 1f)
                {
                    float groundY = terrain.SampleHeight(logicalPos);
                    return new Float3(logicalPos.X, groundY, logicalPos.Z);
                }
            }

            return logicalPos;
        }
    }
}
