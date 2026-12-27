#if XENGINE_EDITOR
using System;
using XEngine.Runtime;

namespace ET.Client
{
    [CreateAssetMenu("ET/BuffScriptableObject", Order = 1)]
    [EnableClass]
    public class BuffScriptableObject : ScriptableObject
    {
        private const string BuffAssetPrefix = "b";
        private const string LegacyBuffAssetPrefix = "Buff";

        public BuffConfig BuffConfig = new();

        public void SyncIdFromName()
        {
            if (TryParseAssetName(BuffAssetPrefix, LegacyBuffAssetPrefix, this.Name, out int id))
            {
                this.BuffConfig.Id = id;
            }
        }

        private static bool TryParseAssetName(string prefix, string legacyPrefix, string assetName, out int id)
        {
            id = 0;
            if (string.IsNullOrEmpty(assetName)) return false;

            string idText = assetName;
            if (assetName.StartsWith(prefix, StringComparison.Ordinal))
            {
                idText = assetName.Substring(prefix.Length);
            }
            else if (assetName.StartsWith(legacyPrefix, StringComparison.Ordinal))
            {
                idText = assetName.Substring(legacyPrefix.Length);
            }

            return int.TryParse(idText, out id);
        }
    }
}
#endif
