using System;
using XEngine.Editor;
using XEngine.OrigamiUI;
using XEngine.PaperUI;
using XEngine.Runtime;

namespace ET
{
    public class ETPackageUpdateWindow : DockPanel
    {
        public override string Title => "ET Package Manager";

        [MenuItem("ET/Package Manager")]
        public static void OpenWindow()
        {
            Debug.Log("[ETPackageUpdateWindow] Manage packages via XEngine Package Manager or xengine-cli package-* commands.");
        }

        public override void OnGUI(Paper paper, float width, float height) { }
    }
}
