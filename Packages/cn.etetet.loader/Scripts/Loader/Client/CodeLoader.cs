using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using XEngine.Runtime;
using XEngine.Runtime.Resources;

namespace ET
{
    [AllowInstance]
    public class CodeLoader : Singleton<CodeLoader>, ISingletonAwake
    {
        private Dictionary<string, TextAsset> dlls;
        private readonly List<Assembly> assemblies = new();

        public void Awake()
        {
        }

        private async ETTask DownloadAsync()
        {
            try
            {
                if (Application.IsEditor)
                {
                    await ETTask.CompletedTask;
                    return;
                }

                this.dlls = new Dictionary<string, TextAsset>
                {
                    ["ET.Model.dll"] = await ResourcesComponent.Instance.LoadAssetAsync<TextAsset>("ET.Model.dll"),
                    ["ET.Model.pdb"] = await ResourcesComponent.Instance.LoadAssetAsync<TextAsset>("ET.Model.pdb"),
                    ["ET.ModelView.dll"] = await ResourcesComponent.Instance.LoadAssetAsync<TextAsset>("ET.ModelView.dll"),
                    ["ET.ModelView.pdb"] = await ResourcesComponent.Instance.LoadAssetAsync<TextAsset>("ET.ModelView.pdb"),
                    ["ET.Hotfix.dll"] = await ResourcesComponent.Instance.LoadAssetAsync<TextAsset>("ET.Hotfix.dll"),
                    ["ET.Hotfix.pdb"] = await ResourcesComponent.Instance.LoadAssetAsync<TextAsset>("ET.Hotfix.pdb"),
                    ["ET.HotfixView.dll"] = await ResourcesComponent.Instance.LoadAssetAsync<TextAsset>("ET.HotfixView.dll"),
                    ["ET.HotfixView.pdb"] = await ResourcesComponent.Instance.LoadAssetAsync<TextAsset>("ET.HotfixView.pdb"),
                };
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }

        public async ETTask Start()
        {
            await DownloadAsync();

            HashSet<string> assemblyNames = new()
            {
                "ET.Core",
                "ET.Loader",
            };

            if (Application.IsEditor)
            {
                assemblyNames.Add("ET.Model");
                assemblyNames.Add("ET.ModelView");
                assemblyNames.Add("ET.Editor");
            }

            Assembly[] domainAssemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (Assembly assembly in domainAssemblies)
            {
                string name = assembly.GetName().Name;
                if (assemblyNames.Contains(name))
                {
                    this.assemblies.Add(assembly);
                }
            }

            List<Assembly> list = new(this.assemblies);

            if (!Application.IsEditor)
            {
                byte[] modelAssBytes = this.dlls["ET.Model.dll"].Bytes;
                byte[] modelPdbBytes = this.dlls["ET.Model.pdb"].Bytes;
                byte[] modelViewAssBytes = this.dlls["ET.ModelView.dll"].Bytes;
                byte[] modelViewPdbBytes = this.dlls["ET.ModelView.pdb"].Bytes;

                Assembly modelAssembly = Assembly.Load(modelAssBytes, modelPdbBytes);
                Assembly modelViewAssembly = Assembly.Load(modelViewAssBytes, modelViewPdbBytes);
                list.Add(modelAssembly);
                list.Add(modelViewAssembly);
            }

            (Assembly hotfixAssembly, Assembly hotfixViewAssembly) = this.LoadHotfix();

            if (hotfixViewAssembly != null)
            {
                list.Add(hotfixViewAssembly);
            }

            list.Add(hotfixAssembly);
            World.Instance.AddSingleton<CodeTypes, Assembly[]>(list.ToArray());
            IStaticMethod start = new StaticMethod(hotfixAssembly, "ET.Entry", "Start");
            start.Run();
        }

        private (Assembly, Assembly) LoadHotfix(bool isReload = false)
        {
            if (Application.IsEditor)
            {
                Assembly hotfixAssembly = null;
                Assembly hotfixViewAssembly = null;

                if (isReload)
                {
                    byte[] hotfixAssBytes = File.ReadAllBytes(Path.Combine(Define.CodeDir, "ET.Hotfix.dll.bytes"));
                    byte[] hotfixPdbBytes = File.ReadAllBytes(Path.Combine(Define.CodeDir, "ET.Hotfix.pdb.bytes"));
                    byte[] hotfixViewAssBytes = File.ReadAllBytes(Path.Combine(Define.CodeDir, "ET.HotfixView.dll.bytes"));
                    byte[] hotfixViewPdbBytes = File.ReadAllBytes(Path.Combine(Define.CodeDir, "ET.HotfixView.pdb.bytes"));
                    (hotfixAssembly, hotfixViewAssembly) = HotfixRuntimeLoader.LoadHotfixPair(
                        hotfixAssBytes, hotfixPdbBytes, hotfixViewAssBytes, hotfixViewPdbBytes);
                }
                else
                {
                    Assembly[] domainAssemblies = AppDomain.CurrentDomain.GetAssemblies();
                    foreach (Assembly assembly in domainAssemblies)
                    {
                        string name = assembly.GetName().Name;
                        if (name == "ET.Hotfix")
                        {
                            hotfixAssembly = assembly;
                            continue;
                        }

                        if (name == "ET.HotfixView")
                        {
                            hotfixViewAssembly = assembly;
                            continue;
                        }

                        if (hotfixAssembly != null && hotfixViewAssembly != null)
                        {
                            break;
                        }
                    }
                }

                return (hotfixAssembly, hotfixViewAssembly);
            }
            else
            {
                byte[] hotfixAssBytes = this.dlls["ET.Hotfix.dll"].Bytes;
                byte[] hotfixPdbBytes = this.dlls["ET.Hotfix.pdb"].Bytes;
                byte[] hotfixViewAssBytes = this.dlls["ET.HotfixView.dll"].Bytes;
                byte[] hotfixViewPdbBytes = this.dlls["ET.HotfixView.pdb"].Bytes;
                (Assembly hotfixAssembly, Assembly hotfixViewAssembly) = HotfixRuntimeLoader.LoadHotfixPair(
                    hotfixAssBytes, hotfixPdbBytes, hotfixViewAssBytes, hotfixViewPdbBytes);
                return (hotfixAssembly, hotfixViewAssembly);
            }
        }

        public void Reload()
        {
            (Assembly hotfixAssembly, Assembly hotfixViewAssembly) = this.LoadHotfix(true);
            List<Assembly> list = new(this.assemblies);
            if (hotfixViewAssembly != null)
            {
                list.Add(hotfixViewAssembly);
            }

            list.Add(hotfixAssembly);
            CodeTypes codeTypes = World.Instance.AddSingleton<CodeTypes, Assembly[]>(list.ToArray());
            codeTypes.CodeProcess();

            Log.Info($"reload dll finish!");
        }
    }
}
