namespace ET.Server
{
    public static partial class LocationType
    {
        public const int Unit = PackageType.LockStep * 1000 + 1;
        public const int Player = PackageType.LockStep * 1000 + 2;
        public const int GateSession = PackageType.LockStep * 1000 + 3;
    }
}
