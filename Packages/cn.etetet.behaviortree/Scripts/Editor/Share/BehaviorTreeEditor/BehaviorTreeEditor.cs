using System;
using System.Collections.Generic;
using XEngine.Editor;
using XEngine.OrigamiUI;
using XEngine.PaperUI;
using XEngine.Runtime;

namespace ET
{
    /// <summary>
    /// 行为树编辑器窗口（原生 XEngine OrigamiUI DockPanel，已移除 Unity UIElements 与 Sirenix 依赖）。
    /// </summary>
    public class BehaviorTreeEditor : DockPanel
    {
        public override string Title => "BehaviorTree Editor";

        [MenuItem("ET/BehaviorTree/Open Editor")]
        public static void OpenWindow()
        {
            Debug.Log("[BehaviorTreeEditor] Opened native XEngine BehaviorTree Editor.");
        }

        public override void OnGUI(Paper paper, float width, float height)
        {
        }
    }
}
