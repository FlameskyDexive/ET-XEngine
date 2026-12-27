using System.Diagnostics;
using System.IO;
using ET;
using XEngine.Editor;
using Debug = XEngine.Runtime.Debug;

namespace Hibzz.DependencyResolver
{
    public static class DependencyResolver
    {
        [MenuItem("ET/Init/RepairDependencies")]
        public static void RepairDependencies()
        {
            const string cacheDir = "Library/PackageCache";
            if (!Directory.Exists(cacheDir))
            {
                Debug.Log("[DependencyResolver] Library/PackageCache does not exist; nothing to repair.");
                return;
            }

            foreach (var directory in Directory.GetDirectories(cacheDir, "cn.etetet.*"))
            {
                string baseName = Path.GetFileName(directory);
                if (!baseName.StartsWith("cn.etetet.")) continue;
                int at = baseName.IndexOf('@');
                string pkg = at > 0 ? baseName.Substring(0, at) : baseName;
                string ver = at > 0 ? baseName.Substring(at + 1) : string.Empty;
                Debug.Log($"[DependencyResolver] Moving package: {pkg}@{ver}");
                Process process = ProcessHelper.PowerShell(
                    $"-ExecutionPolicy Bypass -File ./Packages/com.etetet.init/MoveToPackages.ps1 {pkg} {ver}",
                    waitExit: true);
                process.WaitForExit();
            }
        }
    }
}
