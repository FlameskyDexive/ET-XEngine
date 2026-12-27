using XEngine.Runtime;

namespace YIUIFramework
{
    /// <summary>
    /// 创建一个UI空对象时
    /// 不是UIBase 也不是entity
    /// 就是unity的一个obj而已
    /// </summary>
    public static class YIUIRectFactory
    {
        public static RectTransform CreateUIRect(RectTransform parent)
        {
            var obj  = new GameObject();
            var rect = obj.AddComponent<RectTransform>();
            if (parent != null)
                rect.SetParent(parent);
            return rect;
        }

        //重置为全屏自适应UI
        public static void ResetToFullScreen(this RectTransform self)
        {
            self.AnchorMin          = Float2.Zero;
            self.AnchorMax          = Float2.One;
            self.AnchoredPosition3D = Float3.Zero;
            self.Pivot              = new Vector2(0.5f, 0.5f);
            self.OffsetMax          = Float2.Zero;
            self.OffsetMin          = Float2.Zero;
            self.SizeDelta          = Float2.Zero;
            self.LocalEulerAngles   = Float3.Zero;
            self.LocalScale         = Float3.One;
        }

        //重置位置与旋转
        public static void ResetLocalPosAndRot(this RectTransform self)
        {
            self.LocalPosition = Float3.Zero;
            self.LocalRotation = Quaternion.Identity;
        }

        /// <summary>
        /// 自动重置
        /// 一般情况下就2种 全屏的 那就全部归一
        /// 其他的 那就什么都不改 只修改大小就可以了
        /// </summary>
        public static void AutoReset(this RectTransform self)
        {
            if (self.AnchorMax == Float2.One && self.AnchorMin == Float2.Zero)
            {
                self.ResetToFullScreen();
            }
            else
            {
                self.LocalScale = Float3.One;
            }

            self.ResetLocalPosAndRot();
        }
    }
}
