using System.Collections.Generic;
using XEngine.Runtime;

namespace ET
{
    public static class ScriptableLoader
    {
        public static T? Load<T>(string? name = null) where T : ScriptableObject => null;
        public static List<T> LoadAll<T>() where T : ScriptableObject => new();
    }
}
