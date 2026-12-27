using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace ET
{
    /// <summary>
    /// CoreCLR 可回收 AssemblyLoadContext 热更加载器（替代原版 HybridCLR）。
    /// 桌面/编辑器与服务端使用可回收 ALC 实现热重载；AOT 移动平台后续可扩展接入 com.xengine.ilinterpreter。
    /// </summary>
    public sealed class HotfixAssemblyContext : AssemblyLoadContext
    {
        public HotfixAssemblyContext(string name) : base(name, isCollectible: true)
        {
        }

        protected override Assembly Load(AssemblyName assemblyName)
        {
            // 共享程序集（ET.Core / ET.Loader / ET.Model / XEngine.* 等）回落到默认上下文，避免类型身份分裂。
            return null;
        }
    }

    public static class HotfixRuntimeLoader
    {
        private static HotfixAssemblyContext currentContext;
        private static int generation;

        public static (Assembly Hotfix, Assembly HotfixView) LoadHotfixPair(
            byte[] hotfixDll,
            byte[] hotfixPdb,
            byte[] hotfixViewDll,
            byte[] hotfixViewPdb)
        {
            UnloadCurrent();

            int gen = ++generation;
            HotfixAssemblyContext alc = new($"ET.Hotfix.Gen{gen}");
            currentContext = alc;

            Assembly hotfix = LoadFromBytes(alc, hotfixDll, hotfixPdb);
            Assembly hotfixView = hotfixViewDll != null && hotfixViewDll.Length > 0
                ? LoadFromBytes(alc, hotfixViewDll, hotfixViewPdb)
                : null;

            return (hotfix, hotfixView);
        }

        public static Assembly LoadSingle(byte[] dll, byte[] pdb = null)
        {
            HotfixAssemblyContext alc = currentContext ?? new HotfixAssemblyContext($"ET.Hotfix.Gen{++generation}");
            currentContext = alc;
            return LoadFromBytes(alc, dll, pdb);
        }

        public static void UnloadCurrent()
        {
            if (currentContext == null)
            {
                return;
            }

            HotfixAssemblyContext old = currentContext;
            currentContext = null;
            old.Unload();
        }

        private static Assembly LoadFromBytes(AssemblyLoadContext alc, byte[] dll, byte[] pdb)
        {
            if (dll == null || dll.Length == 0)
            {
                throw new ArgumentException("Hotfix assembly bytes are empty.", nameof(dll));
            }

            using MemoryStream dllStream = new(dll, writable: false);
            if (pdb != null && pdb.Length > 0)
            {
                using MemoryStream pdbStream = new(pdb, writable: false);
                return alc.LoadFromStream(dllStream, pdbStream);
            }

            return alc.LoadFromStream(dllStream);
        }
    }
}
