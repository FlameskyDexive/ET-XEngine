using XEngine.Editor;
using XEngine.Runtime;

namespace ET
{
    public static class ProtoEditor
    {
        [MenuItem("ET/Proto/Proto2CS")]
        public static void Run()
        {
            ProcessHelper.DotNet("./Bin/ET.Proto2CS.dll", "./", true);
            Debug.Log("[ProtoEditor] Executed ET.Proto2CS.dll");
        }

        public static void Init() => Run();
    }
}
