using XEngine.Runtime;

namespace YIUIFramework
{
    /// <summary>
    /// 球面的边界。
    /// </summary>
    public struct SphereBounds
    {
        public SphereBounds(Vector3 center, float radius)
        {
            this.Center = center;
            this.Radius = radius;
        }

        /// <summary>
        /// 获取或设置球体的中心。
        /// </summary>
        public Vector3 Center { get; set; }

        /// <summary>
        /// 获取或设置球体的半径。
        /// </summary>
        public float Radius { get; set; }

        /// <summary>
        /// 检查是否与其他球体相交。
        /// </summary>
        public bool Intersects(SphereBounds bounds)
        {
            var sqrDistance = Float3.LengthSquared(this.Center - bounds.Center);
            var minDistance = this.Radius + bounds.Radius;
            return sqrDistance <= minDistance * minDistance;
        }

        /// <summary>
        /// 检查是否与其他AABB相交。
        /// </summary>
        public bool Intersects(Bounds bounds)
        {
            // 检查球体是否在AABB内部
            if (bounds.Contains(this.Center))
            {
                return true;
            }

            // 检查球体和AABB是否相交。
            var boundsMin = bounds.Min;
            var boundsMax = bounds.Max;

            float s = 0.0f;
            float d = 0.0f;
            if (this.Center.X < boundsMin.X)
            {
                s =  this.Center.X - boundsMin.X;
                d += s * s;
            }
            else if (this.Center.X > boundsMax.X)
            {
                s =  this.Center.X - boundsMax.X;
                d += s * s;
            }

            if (this.Center.Y < boundsMin.Y)
            {
                s =  this.Center.Y - boundsMin.Y;
                d += s * s;
            }
            else if (this.Center.Y > boundsMax.Y)
            {
                s =  this.Center.Y - boundsMax.Y;
                d += s * s;
            }

            if (this.Center.Z < boundsMin.Z)
            {
                s =  this.Center.Z - boundsMin.Z;
                d += s * s;
            }
            else if (this.Center.Z > boundsMax.Z)
            {
                s =  this.Center.Z - boundsMax.Z;
                d += s * s;
            }

            return d <= this.Radius * this.Radius;
        }
    }
}
