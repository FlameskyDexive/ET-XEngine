using XEngine.Editor;
using XEngine.OrigamiUI;
using XEngine.PaperUI;
using XEngine.Runtime;

namespace ET
{
    /// <summary>
    /// 技能/Buff 编辑器窗口（原生 XEngine OrigamiUI DockPanel，已移除 UnityEditor/Odin 依赖）。
    /// </summary>
    public class SpellEditorWindow : DockPanel
    {
        public override string Title => "Spell Editor";

        [MenuItem("ET/Spell/Open Editor")]
        public static void OpenWindow()
        {
            Debug.Log("[SpellEditorWindow] Opened native XEngine Spell Editor.");
        }

        public override void OnGUI(Paper paper, float width, float height)
        {
        }
    }
}
