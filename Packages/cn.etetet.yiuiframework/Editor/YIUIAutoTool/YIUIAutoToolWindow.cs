using XEngine.Editor;
using XEngine.OrigamiUI;
using XEngine.PaperUI;
using XEngine.Runtime;

namespace YIUIFramework.Editor
{
    public abstract class BaseYIUIToolModule
    {
        public virtual string Name => GetType().Name;
        public virtual void Initialize() { }
        public virtual void OnDestroy() { }
    }

    public class YIUIAutoToolWindow : DockPanel
    {
        public override string Title => "YIUI AutoTool";

        [MenuItem("YIUI/AutoTool")]
        public static void OpenWindow()
        {
            Debug.Log("[YIUIAutoToolWindow] Opened native XEngine YIUI AutoTool.");
        }

        public override void OnGUI(Paper paper, float width, float height) { }
    }
}
