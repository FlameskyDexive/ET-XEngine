using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Vector;
using YIUIFramework;

namespace ET.Client
{
    /// <summary>
    /// 窗口缩放淡入淡出动画（原生 XEngine UITween 实现，零 DOTween 依赖）。
    /// </summary>
    public static class WindowFadeAnim
    {
        public static async ETTask In(GameObject gameObject, float time = 0.25f)
        {
            if (YIUIConstHelper.Const.BanDotweenAnim) return;
            if (gameObject == null) return;

            gameObject.SetActive(true);
            RectTransform rt = gameObject.RectTransform;
            if (rt != null)
            {
                Float3 s = YIUIConstHelper.Const.DotweenAnimScale;
                rt.LocalScale = s;
                UITween.ScaleTo(rt, Float2.One, time, UIEase.OutQuad).Forget();
            }

            await ETTask.CompletedTask;
        }

        public static async ETTask Out(GameObject gameObject, float time = 0.25f)
        {
            if (YIUIConstHelper.Const.BanDotweenAnim) return;
            if (gameObject == null) return;

            RectTransform rt = gameObject.RectTransform;
            if (rt != null)
            {
                Float3 s = YIUIConstHelper.Const.DotweenAnimScale;
                rt.LocalScale = Float3.One;
                UITween.ScaleTo(rt, new Float2(s.X, s.Y), time, UIEase.OutQuad).Forget();
            }

            await ETTask.CompletedTask;
            if (gameObject == null) return;

            gameObject.SetActive(false);
            if (rt != null) rt.LocalScale = Float3.One;
        }
    }
}
