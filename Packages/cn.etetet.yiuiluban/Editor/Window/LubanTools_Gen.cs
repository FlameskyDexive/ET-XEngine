using System.Diagnostics;
using ET;
using XEngine.Editor;
using XEngine.Runtime;

namespace YIUI.Luban.Editor
{


    public partial class LubanTools
    {
        [MenuItem("ET/Excel/ExcelExporter")]
        public static void MenuLubanGen()
        {
            GlobalConfig globalConfig = GameResources.Load<GlobalConfig>("GlobalConfig");

            string configType = globalConfig.EditorScripts ? "Json" : "Luban";
            
            Process process = ProcessHelper.DotNet($"./Bin/ET.ExcelExporter.dll {configType}", "./", true);
            //process.WaitForExit();
            //if (process.ExitCode != 0)
            //{
            //    XEngine.Runtime.Debug.LogError($"ExcelExporter 导出失败，ExitCode={process.ExitCode}");
            //    return;
            //}
        }        
    }
}
