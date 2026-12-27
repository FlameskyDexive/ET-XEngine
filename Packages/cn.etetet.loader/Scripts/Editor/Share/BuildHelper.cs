using System;
using XEngine.Editor;
using XEngine.Runtime;

namespace ET
{
    public static class BuildHelper
    {
        public static string BuildFolder = "./Release/{0}/StreamingAssets/";

        [MenuItem("ET/Loader/ReGenerateProjectAssemblyReference")]
        public static void ReGenerateProjectAssemblyReference()
        {
            ProcessHelper.DotNet("Bin/ET.CodeMode.dll --CodeMode=ClientServer", ".", true);
        }

        public static void EnableDefineSymbols(string symbols, bool enable)
        {
            Debug.Log($"[BuildHelper] Define symbol {symbols} => {enable} (configure via ProjectSettings/Build.yaml).");
        }
    }
}
