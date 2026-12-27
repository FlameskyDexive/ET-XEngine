using XEngine.Editor;
using XEngine.OrigamiUI;
using XEngine.PaperUI;
using XEngine.Runtime;

namespace ET
{
    public class ServerCommandLineEditor : DockPanel
    {
        public override string Title => "Server Command Line";

        [MenuItem("ET/Server Command Line")]
        public static void ShowWindow()
        {
            Debug.Log("[ServerCommandLineEditor] Use Bin/ET.App.dll --SceneName=StateSync --StartConfig=Localhost --Process=1");
        }

        [MenuItem("ET/Server/Start StateSync Localhost")]
        public static void StartStateSync()
        {
            ProcessHelper.DotNet("Bin/ET.App.dll --SceneName=StateSync --StartConfig=Localhost --Process=1", ".", false);
        }

        public override void OnGUI(Paper paper, float width, float height) { }
    }
}
