namespace ET
{
    public static class LSConstValue
    {
        [StaticField]
        public static int MatchCount = 1;
        public const int UpdateInterval = 50;
        public const int FrameCountPerSecond = 1000 / UpdateInterval;
        public const int SaveLSWorldFrameCount = 60 * FrameCountPerSecond;
        
        public const string ExcelPackagePath = "./Packages/cn.etetet.config";
    }
}