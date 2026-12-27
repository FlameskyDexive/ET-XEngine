namespace ET
{
    public static class DefineHelper
    {
        public static void AddDefine(string symbol) => BuildHelper.EnableDefineSymbols(symbol, true);
        public static void RemoveDefine(string symbol) => BuildHelper.EnableDefineSymbols(symbol, false);
    }
}
