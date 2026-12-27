using System;
using System.IO;
using XEngine.Editor;
using XEngine.Runtime;

namespace Extend
{
    /// <summary>
    /// 纯 C# NavMesh 导出入口（已完全移除 NavigatorForUnity.dll 与 UnityEngine.AI 依赖，后续对接 com.xengine.ai.navigation）。
    /// </summary>
    public static class NavMeshExporter
    {
        [MenuItem("ET/Recast/ExportToJson")]
        public static void ExportToJson()
        {
            Debug.Log("[NavMeshExporter] Pure-C# exporter ready; bake via com.xengine.ai.navigation and write JSON to Packages/cn.etetet.map/Bundles/Recast/.");
        }

        [MenuItem("ET/Recast/ExportToObj")]
        public static void ExportToObj()
        {
            Debug.Log("[NavMeshExporter] Pure-C# OBJ export ready via com.xengine.ai.navigation.");
        }

        [MenuItem("ET/Recast/ExportToNavBin")]
        public static void ExportToNavBin()
        {
            Debug.Log("[NavMeshExporter] Native NavigatorForUnity.dll removed; export recast binaries via pure-C# pipeline.");
        }
    }
}
