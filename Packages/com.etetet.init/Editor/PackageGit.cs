using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ET
{
    public class PackageGit
    {
        public int Id;
        public string Name;
        public Dictionary<string, string> GitDependencies;
        public Dictionary<string, string[]> ScriptsReferences;
    }

    public static class PackageGitHelper
    {
        private static readonly JsonSerializerOptions s_jsonOptions = new()
        {
            IncludeFields = true,
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
        };

        public static PackageGit Load(string packageJsonPath)
        {
            if (!File.Exists(packageJsonPath))
            {
                throw new Exception($"not found packagegit.json: {packageJsonPath}, retry refresh unity!");
            }

            string packageJsonContent = File.ReadAllText(packageJsonPath);

            PackageGit packageGit = JsonSerializer.Deserialize<PackageGit>(packageJsonContent, s_jsonOptions);
            return packageGit;
        }
    }
}