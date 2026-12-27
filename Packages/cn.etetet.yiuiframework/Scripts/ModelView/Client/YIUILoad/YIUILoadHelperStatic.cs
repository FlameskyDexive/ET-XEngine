using System.Collections.Generic;

namespace ET.Client
{
    public static class YIUILoadHelperStatic
    {
        [StaticField]
        public static Dictionary<XEngine.Runtime.EngineObject, XEngine.Runtime.EngineObject> g_ObjectMap = new();
    }
}
