#if XENGINE_EDITOR
using System;
using XEngine.Runtime;

namespace ET.Client
{
    [CreateAssetMenu("ET/SpellScriptableObject", Order = 2)]
    [EnableClass]
    public class SpellScriptableObject : ScriptableObject
    {
        private const string SpellAssetPrefix = "s";
        private const string LegacySpellAssetPrefix = "Spell";

        public SpellConfig SpellConfig = new();

        public void SyncIdFromName()
        {
            if (TryParseAssetName(SpellAssetPrefix, LegacySpellAssetPrefix, this.Name, out int id))
            {
                this.SpellConfig.Id = id;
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
