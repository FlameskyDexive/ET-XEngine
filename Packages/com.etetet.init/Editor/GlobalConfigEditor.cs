using System;
using System.Diagnostics;
using Hibzz.DependencyResolver;
using XEngine.Editor;
using Debug = XEngine.Runtime.Debug;

namespace ET
{
    public static class GlobalConfigEditor
    {
        [MenuItem("ET/Init/Apply Main Package (StateSync)")]
        public static void SetMainPackageStateSync()
        {
            MainPackageSelector.SetAsMainPackage("cn.etetet.statesync");
        }

        [MenuItem("ET/Init/Refresh CodeMode (ClientServer)")]
        public static void RefreshClientServer()
        {
            Process process = ProcessHelper.DotNet("Bin/ET.CodeMode.dll --CodeMode=ClientServer", ".", true);
            process.WaitForExit();
            if (process.ExitCode != 0)
            {
                Debug.LogError($"[GlobalConfigEditor] 刷新 AssemblyReference 失败，退出码: {process.ExitCode}");
            }
        }
    }
}
