using XEngine.Editor;
using XEngine.OrigamiUI;
using XEngine.PaperUI;
using XEngine.Runtime;

namespace ET
{
    public class BuildEditor : DockPanel
    {
        public override string Title => "ET Build Tool";

        [MenuItem("ET/Build Tool")]
        public static void ShowWindow()
        {
            Debug.Log("[BuildEditor] Opened native XEngine ET Build Tool.");
        }

        [MenuItem("ET/Build/Build Server (DotNet)")]
        public static void BuildServer()
        {
            ProcessHelper.DotNet("build ET.sln -c Release", ".", true);
        }

        public override void OnGUI(Paper paper, float width, float height) { }
    }
}
