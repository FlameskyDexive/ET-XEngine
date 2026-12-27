using XEngine.Editor;
using XEngine.OrigamiUI;
using XEngine.PaperUI;
using XEngine.Runtime;

namespace YIUI.Luban.Editor
{
    public partial class LubanToolsWindow : DockPanel
    {
        public override string Title => "Luban 配置工具";
        public LubanTools LubanTools = new();

        [MenuItem("ET/Luban/配置工具")]
        public static void OpenWindow()
        {
            LubanTools.CloseWindow = CloseWindow;
            LubanTools.CloseWindowRefresh = CloseWindowRefresh;
            Debug.Log("[LubanToolsWindow] Opened Luban Tools panel.");
        }

        [MenuItem("ET/Luban/初始化 LubanGen 包")]
        public static void InitGenMenu()
        {
            var tools = new LubanTools();
            if (!tools.GenPackageExists())
            {
                tools.InitGen();
            }
            else
            {
                Debug.Log("[LubanToolsWindow] LubanGen package already exists.");
            }
        }

        public static void CloseWindow() { }

        public static void CloseWindowRefresh()
        {
            LubanTools.ReGenerateProjectAssemblyReference();
        }

        public override void OnGUI(Paper paper, float width, float height)
        {
            // Native OrigamiUI panel rendering hooks into LubanTools operations.
        }
    }
}
