using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using XEngine.Runtime;
using XEngine.Vector;

namespace ET
{
    [System.Serializable]
    public abstract class BTNode : Object
    {
#if XENGINE
        [DisplayAsString]
#endif
        public int Id;
        
        [LabelText("子节点")]
        [PropertyOrder(100)]
#if XENGINE
        [HideInInspector]
#endif
        public List<BTNode> Children = new();

        // 主要用于行为树编辑器保存一些显示层的数据
#if XENGINE_EDITOR
        public const float EditorNodeWidthMin = 250f;
        public const float EditorNodeWidthDefault = 300f;
        public const float EditorHorizontalSpacingDefault = 50f;

        [BsonIgnore]
        [PropertyOrder(99)]
        [TextArea]
        [ShowIf("@!DescCollapsed")]
        public string Desc;
        
        [BsonIgnore]
        [HideInInspector]
        public bool IsCollapsed;
        
        [BsonIgnore]
        [HideInInspector]
        public bool ChildrenCollapsed;

        [BsonIgnore]
        [HideInInspector]
        public bool DescCollapsed = true; // 默认折叠说明

        [BsonIgnore]
        [HideInInspector]
        public bool EditorLayoutVisible;

        [BsonIgnore]
        [PropertyOrder(98)]
        [HideInInspector]
        [FoldoutGroup("编辑器布局", Expanded = false)]
        [ShowIf("@EditorLayoutVisible")]
        [LabelText("节点宽度")]
        [Min(EditorNodeWidthMin)]
        public float EditorNodeWidth = EditorNodeWidthDefault;

        [BsonIgnore]
        [PropertyOrder(97)]
        [FoldoutGroup("编辑器布局", Expanded = false)]
        [ShowIf("@EditorLayoutVisible")]
        [LabelText("水平间距")]
        public float EditorHorizontalSpacing = EditorHorizontalSpacingDefault;

        [BsonIgnore]
        [HideInInspector]
        public Float2 Position;
#endif
    }
}
