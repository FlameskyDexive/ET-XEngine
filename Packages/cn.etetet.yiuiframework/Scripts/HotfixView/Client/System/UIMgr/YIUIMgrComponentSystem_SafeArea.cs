using XEngine.Vector;
using YIUIFramework;

namespace ET.Client
{
    public static partial class YIUIMgrComponentSystem
    {
        internal static void InitSafeArea(this YIUIMgrComponent self)
        {
            float safeAreaX = YIUIConstHelper.Const.SafeAreaX;
            float safeAreaY = YIUIConstHelper.Const.SafeAreaY;
            float width = YIUIConstHelper.Const.DesignScreenWidth_F - self.GetSafeValue(safeAreaX);
            float height = YIUIConstHelper.Const.DesignScreenHeight_F - self.GetSafeValue(safeAreaY);

            YIUIMgrComponent.g_SafeArea = new Rect(safeAreaX, safeAreaY, safeAreaX + width, safeAreaY + height);
            self.InitUISafeArea();
        }

        private static float GetSafeValue(this YIUIMgrComponent self, float safeValue)
        {
            return YIUIConstHelper.Const.DoubleSafe ? safeValue * 2 : safeValue;
        }

        private static void InitUISafeArea(this YIUIMgrComponent self)
        {
            if (self.UILayerRoot == null) return;
            float minX = YIUIMgrComponent.g_SafeArea.Min.X;
            float minY = YIUIMgrComponent.g_SafeArea.Min.Y;
            self.UILayerRoot.AnchoredPosition = new Float2(minX, -minY);
            if (YIUIConstHelper.Const.DoubleSafe)
            {
                self.UILayerRoot.OffsetMax = new Float2(-minX, self.UILayerRoot.OffsetMax.Y);
                self.UILayerRoot.OffsetMin = new Float2(self.UILayerRoot.OffsetMin.X, minY);
            }
            else
            {
                self.UILayerRoot.OffsetMax = new Float2(0f, self.UILayerRoot.OffsetMax.Y);
                self.UILayerRoot.OffsetMin = new Float2(self.UILayerRoot.OffsetMin.X, 0f);
            }
        }
    }
}
