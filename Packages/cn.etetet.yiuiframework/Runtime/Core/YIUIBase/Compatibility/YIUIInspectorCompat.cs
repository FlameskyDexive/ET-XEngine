using System;

namespace YIUIFramework
{
    public enum DataFormat
    {
        Binary = 0,
        JSON = 1,
        Nodes = 2,
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class ButtonGroupAttribute : Attribute
    {
        public string Name { get; }
        public ButtonGroupAttribute(string name = "_DefaultGroup", float order = 0f) { Name = name; }
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public sealed class DetailedInfoBoxAttribute : Attribute
    {
        public string Message { get; }
        public string Details { get; }
        public DetailedInfoBoxAttribute(string message, string details, XEngine.Runtime.InfoMessageType infoMessageType = XEngine.Runtime.InfoMessageType.Info, string visibleIf = null)
        {
            Message = message;
            Details = details;
        }
    }

    public enum DictionaryDisplayOptions
    {
        OneLine = 0,
        Foldout = 1,
        ExpandedFoldout = 2,
        CollapsedFoldout = 3,
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class DictionaryDrawerSettingsAttribute : Attribute
    {
        public string KeyLabel { get; set; }
        public string ValueLabel { get; set; }
        public bool IsReadOnly { get; set; }
        public bool ShowIndexLabels { get; set; }
        public DictionaryDisplayOptions DisplayMode { get; set; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Class)]
    public sealed class InlineEditorAttribute : Attribute
    {
        public object InlineEditorObjectFieldMode { get; set; }
        public bool Expanded { get; set; }
        public bool DrawHeader { get; set; }
        public bool DrawGUIKit { get; set; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class OdinSerializeAttribute : XEngine.Echo.SerializeFieldAttribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class OnInspectorInitAttribute : Attribute
    {
        public OnInspectorInitAttribute(string action = null) { }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class OnStateUpdateAttribute : Attribute
    {
        public string Action { get; }
        public OnStateUpdateAttribute(string action) { Action = action; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class SearchableAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class DisallowMultipleComponentAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class ExecuteInEditModeAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class TableListAttribute : Attribute
    {
        public bool ShowIndexLabels { get; set; }
        public bool IsReadOnly { get; set; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class TableColumnWidthAttribute : Attribute
    {
        public int Width { get; }
        public bool Resizable { get; set; } = true;
        public TableColumnWidthAttribute(int width, bool resizable = true) { Width = width; Resizable = resizable; }
    }
}
