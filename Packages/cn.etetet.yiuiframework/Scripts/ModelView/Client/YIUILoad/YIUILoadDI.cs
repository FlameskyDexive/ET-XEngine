using System;
using XEngine.Runtime;

namespace ET.Client
{
    /// <summary>
    /// 注入加载方法（对接 XEngine.Runtime.EngineObject）。
    /// </summary>
    public static partial class YIUILoadDI
    {
        [StaticField]
        public static Func<string, string, Type, (EngineObject, int)> LoadAssetFunc { get; set; }

        [StaticField]
        public static Func<string, string, Type, ETTask<(EngineObject, int)>> LoadAssetAsyncFunc { get; set; }

        [StaticField]
        public static Func<string, string, bool> VerifyAssetValidityFunc { get; set; }

        [StaticField]
        public static Action<int> ReleaseAction { get; set; }

        [StaticField]
        public static Action ReleaseAllAction { get; set; }
    }
}
