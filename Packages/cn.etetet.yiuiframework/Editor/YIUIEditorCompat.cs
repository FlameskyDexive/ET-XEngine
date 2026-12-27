using System;

namespace YIUIFramework.Editor
{
    public enum SdfIconType { None, Gear, InfoCircle, CheckCircle, Play, Search, Trash, FolderOpen, ExclamationTriangle, Refresh, Wrench, ArrowRepeat, Eye, List, Box, Star, Lightning, Plus, X, Download, Upload, FileCode, CodeSlash, Image, Images, Bug }
    public enum IconAlignment { LeftOfText, RightOfText, LeftEdge, RightEdge }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class TableColumnWidthAttribute : Attribute
    {
        public TableColumnWidthAttribute(int width, bool resizable = true) { }
    }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class HideLabelAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class LabelTextAttribute : Attribute
    {
        public string Text { get; }
        public SdfIconType Icon { get; set; }
        public IconAlignment IconAlignment { get; set; }
        public LabelTextAttribute(string text) { Text = text; }
    }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class ButtonAttribute : Attribute
    {
        public string Name { get; }
        public SdfIconType Icon { get; set; }
        public IconAlignment IconAlignment { get; set; }
        public int ButtonHeight { get; set; }
        public ButtonAttribute(string name = null) { Name = name; }
        public ButtonAttribute(int buttonHeight) { ButtonHeight = buttonHeight; }
    }
}
