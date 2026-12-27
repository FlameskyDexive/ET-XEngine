using XEngine.Runtime;

namespace YIUIFramework
{
    public static class RectTransformExtensions
    {
        private static Vector3[] corners = new Vector3[4];

        /// <summary>
        /// 获取世界中心位置
        /// </summary>
        public static Vector3 GetWorldCenter(this RectTransform transform)
        {
            transform.GetWorldCorners(corners);
            return (corners[0] + corners[2]) / 2;
        }

        /// <summary>
        /// 获取世界中心位置 X
        /// </summary>
        public static float GetWorldCenterX(this RectTransform transform)
        {
            transform.GetWorldCorners(corners);
            return (corners[0].X + corners[2].X) / 2;
        }

        /// <summary>
        /// 获取世界中心位置 Y
        /// </summary>
        public static float GetWorldCenterY(this RectTransform transform)
        {
            transform.GetWorldCorners(corners);
            return (corners[0].Y + corners[2].Y) / 2;
        }

        /// <summary>
        /// 获取世界中心位置 Z
        /// </summary>
        public static float GetWorldCenterZ(this RectTransform transform)
        {
            transform.GetWorldCorners(corners);
            return (corners[0].Z + corners[2].Z) / 2;
        }
    }
}
