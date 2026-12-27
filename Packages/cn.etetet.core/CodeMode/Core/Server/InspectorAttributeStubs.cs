#if DOTNET
using System;

namespace XEngine.Runtime
{
    public enum ButtonSizes
    {
        Small = 20,
        Medium = 26,
        Large = 36,
        Gigantic = 52,
    }

    public enum TitleAlignments
    {
        Left,
        Centered,
        Right,
        Split,
    }

    public enum InfoMessageType
    {
        None,
        Info,
        Warning,
        Error,
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class ShowInInspectorAttribute : Attribute
    {
        public bool ReadOnly { get; set; }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class HideInInspectorAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class RangeAttribute : Attribute
    {
        public float Min { get; }
        public float Max { get; }
        public RangeAttribute(float min, float max) { Min = min; Max = max; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public class HeaderAttribute : Attribute
    {
        public string Text { get; }
        public HeaderAttribute(string text) { Text = text; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public class SpaceAttribute : Attribute
    {
        public float Height { get; }
        public SpaceAttribute(float height = 8f) { Height = height; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method)]
    public class TooltipAttribute : Attribute
    {
        public string Text { get; }
        public TooltipAttribute(string text) { Text = text; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class ReadOnlyAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public class ButtonAttribute : Attribute
    {
        public string Label { get; }
        public int ButtonHeight { get; set; }
        public ButtonAttribute(string label = null) { Label = label; }
        public ButtonAttribute(ButtonSizes size) { ButtonHeight = (int)size; }
        public ButtonAttribute(int buttonHeight) { ButtonHeight = buttonHeight; }
        public ButtonAttribute(string label, ButtonSizes size) { Label = label; ButtonHeight = (int)size; }
        public ButtonAttribute(string label, int buttonHeight) { Label = label; ButtonHeight = buttonHeight; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public class ShowIfAttribute : Attribute
    {
        public string ConditionMember { get; }
        public object OptionalValue { get; }
        public ShowIfAttribute(string conditionMember) { ConditionMember = conditionMember; }
        public ShowIfAttribute(string conditionMember, object optionalValue) { ConditionMember = conditionMember; OptionalValue = optionalValue; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public class HideIfAttribute : Attribute
    {
        public string ConditionMember { get; }
        public object OptionalValue { get; }
        public HideIfAttribute(string conditionMember) { ConditionMember = conditionMember; }
        public HideIfAttribute(string conditionMember, object optionalValue) { ConditionMember = conditionMember; OptionalValue = optionalValue; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public class EnableIfAttribute : Attribute
    {
        public string ConditionMember { get; }
        public object OptionalValue { get; }
        public EnableIfAttribute(string conditionMember) { ConditionMember = conditionMember; }
        public EnableIfAttribute(string conditionMember, object optionalValue) { ConditionMember = conditionMember; OptionalValue = optionalValue; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public class DisableIfAttribute : Attribute
    {
        public string ConditionMember { get; }
        public object OptionalValue { get; }
        public DisableIfAttribute(string conditionMember) { ConditionMember = conditionMember; }
        public DisableIfAttribute(string conditionMember, object optionalValue) { ConditionMember = conditionMember; OptionalValue = optionalValue; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class TextAreaAttribute : Attribute
    {
        public int MinLines { get; }
        public int MaxLines { get; }
        public TextAreaAttribute(int minLines = 3, int maxLines = 5) { MinLines = minLines; MaxLines = maxLines; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class MinAttribute : Attribute
    {
        public float Min { get; }
        public MinAttribute(float min) { Min = min; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class MaxAttribute : Attribute
    {
        public float Max { get; }
        public MaxAttribute(float max) { Max = max; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class MultilineAttribute : Attribute
    {
        public int Lines { get; }
        public MultilineAttribute(int lines = 3) { Lines = lines; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class DelayedAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class InspectorNameAttribute : Attribute
    {
        public string DisplayName { get; }
        public InspectorNameAttribute(string displayName) { DisplayName = displayName; }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class AddComponentMenuAttribute : Attribute
    {
        public string Path { get; }
        public string Icon { get; }
        public AddComponentMenuAttribute(string path, string icon = "") { Path = path; Icon = icon; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public abstract class PropertyGroupAttribute : Attribute
    {
        public string GroupID { get; }
        public float Order { get; set; }
        protected PropertyGroupAttribute(string groupId, float order = 0f) { GroupID = groupId; Order = order; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class BoxGroupAttribute : PropertyGroupAttribute
    {
        public bool ShowLabel { get; set; }
        public bool CenterLabel { get; set; }
        public BoxGroupAttribute(string group = "_DefaultBox", bool showLabel = true, bool centerLabel = false, float order = 0f)
            : base(group, order) { ShowLabel = showLabel; CenterLabel = centerLabel; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class FoldoutGroupAttribute : PropertyGroupAttribute
    {
        public bool Expanded { get; set; }
        public FoldoutGroupAttribute(string groupName, float order = 0f) : base(groupName, order) { }
        public FoldoutGroupAttribute(string groupName, bool expanded, float order = 0f) : base(groupName, order) { Expanded = expanded; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class TitleGroupAttribute : PropertyGroupAttribute
    {
        public string Subtitle { get; set; }
        public TitleAlignments Alignment { get; set; }
        public bool HorizontalLine { get; set; }
        public bool BoldTitle { get; set; }
        public bool Indent { get; set; }
        public TitleGroupAttribute(string title, string subtitle = null, TitleAlignments alignment = TitleAlignments.Left, bool horizontalLine = true, bool boldTitle = true, bool indent = false, float order = 0f)
            : base(title, order) { Subtitle = subtitle; Alignment = alignment; HorizontalLine = horizontalLine; BoldTitle = boldTitle; Indent = indent; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class TabGroupAttribute : PropertyGroupAttribute
    {
        public string TabName { get; }
        public TabGroupAttribute(string tab, float order = 0f) : base("_DefaultTabGroup", order) { TabName = tab; }
        public TabGroupAttribute(string group, string tab, float order = 0f) : base(group, order) { TabName = tab; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class HorizontalGroupAttribute : PropertyGroupAttribute
    {
        public float Width { get; set; }
        public float MarginLeft { get; set; }
        public float MarginRight { get; set; }
        public float LabelWidth { get; set; }
        public float Gap { get; set; } = 6f;
        public string Title { get; set; }
        public HorizontalGroupAttribute(string group = "_DefaultHorizontalGroup", float width = 0f, float marginLeft = 0f, float marginRight = 0f, float order = 0f)
            : base(group, order) { Width = width; MarginLeft = marginLeft; MarginRight = marginRight; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class VerticalGroupAttribute : PropertyGroupAttribute
    {
        public float PaddingTop { get; set; }
        public float PaddingBottom { get; set; }
        public VerticalGroupAttribute(string group = "_DefaultVerticalGroup", float order = 0f) : base(group, order) { }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method)]
    public sealed class PropertyOrderAttribute : Attribute
    {
        public float Order { get; }
        public PropertyOrderAttribute(float order = 0f) { Order = order; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class PropertySpaceAttribute : Attribute
    {
        public float SpaceBefore { get; set; }
        public float SpaceAfter { get; set; }
        public PropertySpaceAttribute(float spaceBefore = 8f, float spaceAfter = 0f) { SpaceBefore = spaceBefore; SpaceAfter = spaceAfter; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method)]
    public sealed class IndentAttribute : Attribute
    {
        public int IndentLevel { get; }
        public IndentAttribute(int indentLevel = 1) { IndentLevel = indentLevel; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum)]
    public sealed class LabelTextAttribute : Attribute
    {
        public string Text { get; }
        public bool NicifyText { get; set; }
        public LabelTextAttribute(string text) { Text = text; }
        public LabelTextAttribute(string text, bool nicifyText) { Text = text; NicifyText = nicifyText; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Class | AttributeTargets.Struct)]
    public sealed class HideLabelAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Class | AttributeTargets.Struct)]
    public sealed class LabelWidthAttribute : Attribute
    {
        public float Width { get; }
        public LabelWidthAttribute(float width) { Width = width; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class SuffixLabelAttribute : Attribute
    {
        public string Label { get; }
        public bool Overlay { get; set; }
        public SuffixLabelAttribute(string label, bool overlay = false) { Label = label; Overlay = overlay; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class TitleAttribute : Attribute
    {
        public string Title { get; }
        public string Subtitle { get; set; }
        public TitleAlignments TitleAlignment { get; set; }
        public bool HorizontalLine { get; set; }
        public bool Bold { get; set; }
        public TitleAttribute(string title, string subtitle = null, TitleAlignments titleAlignment = TitleAlignments.Left, bool horizontalLine = true, bool bold = true)
        {
            Title = title;
            Subtitle = subtitle;
            TitleAlignment = titleAlignment;
            HorizontalLine = horizontalLine;
            Bold = bold;
        }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
    public sealed class InfoBoxAttribute : Attribute
    {
        public string Message { get; }
        public InfoMessageType InfoMessageType { get; set; }
        public string VisibleIf { get; set; }
        public InfoBoxAttribute(string message, InfoMessageType infoMessageType = InfoMessageType.Info, string visibleIf = null)
        {
            Message = message;
            InfoMessageType = infoMessageType;
            VisibleIf = visibleIf;
        }
        public InfoBoxAttribute(string message, string visibleIf)
        {
            Message = message;
            InfoMessageType = InfoMessageType.Info;
            VisibleIf = visibleIf;
        }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class DisplayAsStringAttribute : Attribute
    {
        public bool Overflow { get; set; }
        public float FontSize { get; set; }
        public DisplayAsStringAttribute(bool overflow = true) { Overflow = overflow; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method)]
    public sealed class GUIColorAttribute : Attribute
    {
        public GUIColorAttribute(float r, float g, float b, float a = 1f) { }
        public GUIColorAttribute(string colorOrExpression) { }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Class | AttributeTargets.Struct)]
    public sealed class InlinePropertyAttribute : Attribute
    {
        public float LabelWidth { get; set; }
        public InlinePropertyAttribute(float labelWidth = 0f) { LabelWidth = labelWidth; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Class | AttributeTargets.Struct)]
    public sealed class HideReferenceObjectPickerAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class HideMonoScriptAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class RequiredAttribute : Attribute
    {
        public string ErrorMessage { get; set; }
        public InfoMessageType MessageType { get; set; }
        public RequiredAttribute() { MessageType = InfoMessageType.Error; }
        public RequiredAttribute(string errorMessage, InfoMessageType messageType = InfoMessageType.Error) { ErrorMessage = errorMessage; MessageType = messageType; }
        public RequiredAttribute(InfoMessageType messageType) { MessageType = messageType; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
    public sealed class ValidateInputAttribute : Attribute
    {
        public string Condition { get; }
        public string DefaultMessage { get; set; }
        public InfoMessageType MessageType { get; set; }
        public ValidateInputAttribute(string condition, string defaultMessage = null, InfoMessageType messageType = InfoMessageType.Error)
        {
            Condition = condition;
            DefaultMessage = defaultMessage;
            MessageType = messageType;
        }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method)]
    public sealed class DisableInPlayModeAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method)]
    public sealed class DisableInEditorModeAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method)]
    public sealed class HideInPlayModeAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Method)]
    public sealed class HideInEditorModeAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
    public sealed class OnValueChangedAttribute : Attribute
    {
        public string Action { get; }
        public bool IncludeChildren { get; set; }
        public OnValueChangedAttribute(string action, bool includeChildren = false) { Action = action; IncludeChildren = includeChildren; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class EnumToggleButtonsAttribute : Attribute { }

    public interface IValueDropdownItem
    {
        string GetText();
        object GetValue();
    }

    public readonly struct ValueDropdownItem : IValueDropdownItem
    {
        public string Text { get; }
        public object Value { get; }
        public ValueDropdownItem(string text, object value) { Text = text; Value = value; }
        public string GetText() => Text;
        public object GetValue() => Value;
        public override string ToString() => Text;
    }

    public readonly struct ValueDropdownItem<T> : IValueDropdownItem
    {
        public string Text { get; }
        public T Value { get; }
        public ValueDropdownItem(string text, T value) { Text = text; Value = value; }
        public string GetText() => Text;
        public object GetValue() => Value;
        public override string ToString() => Text;
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class ValueDropdownAttribute : Attribute
    {
        public string ValuesGetter { get; }
        public string DropdownTitle { get; set; }
        public ValueDropdownAttribute(string valuesGetter) { ValuesGetter = valuesGetter; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class ListDrawerSettingsAttribute : Attribute
    {
        public bool ShowFoldout { get; set; } = true;
        public bool DefaultExpanded { get; set; }
        public bool HideAddButton { get; set; }
        public bool HideRemoveButton { get; set; }
        public bool IsReadOnly { get; set; }
        public bool DraggableItems { get; set; } = true;
        public bool ShowIndexLabels { get; set; } = true;
        public bool ShowItemCount { get; set; } = true;
        public string ListElementLabelName { get; set; }
        public string CustomAddFunction { get; set; }
        public string CustomRemoveIndexFunction { get; set; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class FolderPathAttribute : Attribute
    {
        public string ParentFolder { get; set; }
        public bool AbsolutePath { get; set; }
        public bool RequireExistingPath { get; set; }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class FilePathAttribute : Attribute
    {
        public string ParentFolder { get; set; }
        public bool AbsolutePath { get; set; }
        public string Extensions { get; set; }
        public bool RequireExistingPath { get; set; }
    }
}
#endif
