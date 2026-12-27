using System.Diagnostics;
using XEngine.Editor;
using Debug = XEngine.Runtime.Debug;

namespace ET
{
    public static class CodeModeEditor
    {
        [MenuItem("ET/Init/CodeMode")]
        public static void Init()
        {
            var globalConfig = XEngine.Runtime.GameResources.Load<GlobalConfig>("GlobalConfig");
            string mode = globalConfig != null ? globalConfig.CodeMode.ToString() : "ClientServer";
            Process process = ProcessHelper.DotNet($"Bin/ET.CodeMode.dll --CodeMode={mode}", ".", true);
            process.WaitForExit();
            Debug.Log($"[CodeModeEditor] Refreshed CodeMode={mode}, exit={process.ExitCode}");
        }
    }
}
