using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ET
{
    public static class EditorResHelper
    {
        public static List<string> GetAllResourcePath(string dirName, bool containsSubDir)
        {
            var option = containsSubDir ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            return Directory.Exists(dirName) ? Directory.GetFiles(dirName, "*", option).ToList() : new List<string>();
        }

        public static List<string> GetPrefabsAndScenes(string path)
        {
            if (!Directory.Exists(path)) return new List<string>();
            return Directory.GetFiles(path, "*.*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".scene", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
