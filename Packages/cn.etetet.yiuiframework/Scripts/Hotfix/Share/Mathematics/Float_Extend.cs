using XEngine.Vector;

namespace ET
{
    public static class Float_Extend
    {
        //Float3.equals 的精度非常高,
        //这里提供一个精度更低的比较方法
        public static bool Approximately(this Float3 a, Float3 b, float epsilon = 0.001f)
        {
            bool xEqual = Maths.Abs(a.X - b.X) < epsilon;
            bool yEqual = Maths.Abs(a.Y - b.Y) < epsilon;
            bool zEqual = Maths.Abs(a.Z - b.Z) < epsilon;
            return xEqual && yEqual && zEqual;
        }

        public static bool ApproximatelyXZ(this Float3 a, Float3 b, float epsilon = 0.001f)
        {
            bool xEqual = Maths.Abs(a.X - b.X) < epsilon;
            bool zEqual = Maths.Abs(a.Z - b.Z) < epsilon;
            return xEqual && zEqual;
        }

        public static bool Approximately(this Float2 a, Float2 b, float epsilon = 0.001f)
        {
            bool xEqual = Maths.Abs(a.X - b.X) < epsilon;
            bool yEqual = Maths.Abs(a.Y - b.Y) < epsilon;
            return xEqual && yEqual;
        }

        public static bool Approximately(this Float4 a, Float4 b, float epsilon = 0.001f)
        {
            bool xEqual = Maths.Abs(a.X - b.X) < epsilon;
            bool yEqual = Maths.Abs(a.Y - b.Y) < epsilon;
            bool zEqual = Maths.Abs(a.Z - b.Z) < epsilon;
            bool wEqual = Maths.Abs(a.W - b.W) < epsilon;
            return xEqual && yEqual && zEqual && wEqual;
        }
    }
}