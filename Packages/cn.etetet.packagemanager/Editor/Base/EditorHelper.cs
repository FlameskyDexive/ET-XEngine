using System.IO;

namespace ET
{
    public static class EditorHelper
    {
        public static string GetProjPath() => Directory.GetCurrentDirectory();
        public static string GetProjPath(string relativePath) => Path.Combine(Directory.GetCurrentDirectory(), relativePath);
    }
}
