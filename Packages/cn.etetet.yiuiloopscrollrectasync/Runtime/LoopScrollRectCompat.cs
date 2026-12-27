using System;
using XEngine.Runtime;
using XEngine.Vector;

namespace XEngine.Runtime.UI
{
    public enum CanvasUpdate
    {
        Prelayout = 0,
        Layout = 1,
        PostLayout = 2,
        PreRender = 3,
        LatePreRender = 4,
        MaxUpdateValue = 5
    }

    public struct DrivenRectTransformTracker
    {
        public void Add(EngineObject driver, RectTransform rectTransform, DrivenTransformProperties drivenProperties) { }
        public void Clear() { }
    }

    [Flags]
    public enum DrivenTransformProperties
    {
        None = 0,
        All = -1,
        AnchoredPositionX = 2,
        AnchoredPositionY = 4,
        AnchoredPositionZ = 8,
        Rotation = 16,
        ScaleX = 32,
        ScaleY = 64,
        ScaleZ = 128,
        AnchorMinX = 256,
        AnchorMinY = 512,
        AnchorMaxX = 1024,
        AnchorMaxY = 2048,
        SizeDeltaX = 4096,
        SizeDeltaY = 8192,
        PivotX = 16384,
        PivotY = 32768,
        AnchoredPosition = AnchoredPositionX | AnchoredPositionY,
        AnchoredPosition3D = AnchoredPositionX | AnchoredPositionY | AnchoredPositionZ,
        Scale = ScaleX | ScaleY | ScaleZ,
        AnchorMin = AnchorMinX | AnchorMinY,
        AnchorMax = AnchorMaxX | AnchorMaxY,
        Anchors = AnchorMin | AnchorMax,
        SizeDelta = SizeDeltaX | SizeDeltaY,
        Pivot = PivotX | PivotY
    }

    public static class RectTransformUtility
    {
        public static bool ScreenPointToLocalPointInRectangle(RectTransform rect, Float2 screenPoint, Camera cam, out Float2 localPoint)
        {
            localPoint = Float2.Zero;
            if (rect == null) return false;
            var local = rect.Transform.InverseTransformPoint(new Float3(screenPoint.X, screenPoint.Y, 0f));
            localPoint = new Float2(local.X, local.Y);
            return true;
        }
    }

    [Serializable]
    public class UnityEvent<T>
    {
        private Action<T> m_Listeners;
        public void AddListener(Action<T> call) => m_Listeners += call;
        public void RemoveListener(Action<T> call) => m_Listeners -= call;
        public void RemoveAllListeners() => m_Listeners = null;
        public void Invoke(T arg0) => m_Listeners?.Invoke(arg0);
    }

    public struct Matrix4x4
    {
        public Float4x4 Value;
        public static implicit operator Matrix4x4(Float4x4 m) => new() { Value = m };
        public static implicit operator Float4x4(Matrix4x4 m) => m.Value;

        public Float3 MultiplyPoint3x4(Float3 point)
        {
            return Float4x4.TransformPoint(new Float4(point, 1f), Value).XYZ;
        }
    }
}
