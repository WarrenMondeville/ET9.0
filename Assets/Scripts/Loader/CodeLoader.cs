using System;
using System.Collections.Generic;
using System.Reflection;
using HybridCLR;
using UnityEngine;

namespace ET
{
    public class CodeLoader: Singleton<CodeLoader>, ISingletonAwake
    {
        private Assembly modelAssembly;
        private Assembly viewAssembly;

        private Dictionary<string, TextAsset> dlls;
        private Dictionary<string, TextAsset> aotDlls;

        public void Awake()
        {
        }

        private async ETTask DownloadAsync()
        {
            if (!Define.IsEditor)
            {
                this.dlls = await ResourcesComponent.Instance.LoadAllAssetsAsync<TextAsset>($"Assets/Res/loader/Bundles/Code/ET.Model.dll.bytes");
                if (Define.EnableIL2CPP)
                {
                    this.aotDlls = await ResourcesComponent.Instance.LoadAllAssetsAsync<TextAsset>($"Assets/Res/loader/Bundles/AotDlls/mscorlib.dll.bytes");
                }
            }
        }

        public async ETTask Start()
        {
            await DownloadAsync();
            
            if (!Define.IsEditor)
            {
                byte[] modelAssBytes = this.dlls["ET.Model.dll"].bytes;
                byte[] modelPdbBytes = this.dlls["ET.Model.pdb"].bytes;
                byte[] viewAssBytes = this.dlls["ET.View.dll"].bytes;
                byte[] viewPdbBytes = this.dlls["ET.View.pdb"].bytes;
                // 如果需要测试，可替换成下面注释的代码直接加载Packages/cn.etetet.loader/Code/ET.Model.dll.bytes，但真正打包时必须使用上面的代码
                //modelAssBytes = File.ReadAllBytes(Path.Combine(Define.CodeDir, "ET.Model.dll.bytes"));
                //modelPdbBytes = File.ReadAllBytes(Path.Combine(Define.CodeDir, "ET.Model.pdb.bytes"));
                //viewAssBytes = File.ReadAllBytes(Path.Combine(Define.CodeDir, "ET.View.dll.bytes"));
                //viewPdbBytes = File.ReadAllBytes(Path.Combine(Define.CodeDir, "ET.View.pdb.bytes"));

                if (Define.EnableIL2CPP)
                {
                    foreach (var kv in this.aotDlls)
                    {
                        TextAsset textAsset = kv.Value;
                        RuntimeApi.LoadMetadataForAOTAssembly(textAsset.bytes, HomologousImageMode.SuperSet);
                    }
                }
                this.modelAssembly = Assembly.Load(modelAssBytes, modelPdbBytes);
                this.viewAssembly = Assembly.Load(viewAssBytes, viewPdbBytes);
            }
            else
            {
                // Editor: hot-update assemblies are already loaded as Editor plugins
                // (Assets/Plugins/ET/Editor). Reusing them keeps type identity consistent
                // with ET.Core/ET.Loader; loading the same bytes again would create a
                // second ET.Model/ET.View identity and break EventSystem invokers.
                this.modelAssembly = GetLoadedAssembly("ET.Model");
                this.viewAssembly = GetLoadedAssembly("ET.View");
            }

            World.Instance.AddSingleton<CodeTypes, Assembly[]>(new[]
            {
                typeof (World).Assembly, typeof (Init).Assembly, this.modelAssembly, this.viewAssembly
            });

            IStaticMethod start = new StaticMethod(this.modelAssembly, "ET.Entry", "Start");
            start.Run();
        }

        private static Assembly GetLoadedAssembly(string name)
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.GetName().Name == name)
                {
                    return assembly;
                }
            }
            throw new Exception($"assembly not loaded: {name}, please run Source/build-client.ps1");
        }

        public void Reload()
        {
            if (!Define.IsEditor)
            {
                byte[] modelAssBytes = this.dlls["ET.Model.dll"].bytes;
                byte[] modelPdbBytes = this.dlls["ET.Model.pdb"].bytes;
                byte[] viewAssBytes = this.dlls["ET.View.dll"].bytes;
                byte[] viewPdbBytes = this.dlls["ET.View.pdb"].bytes;
                this.modelAssembly = Assembly.Load(modelAssBytes, modelPdbBytes);
                this.viewAssembly = Assembly.Load(viewAssBytes, viewPdbBytes);
            }
            else
            {
                this.modelAssembly = GetLoadedAssembly("ET.Model");
                this.viewAssembly = GetLoadedAssembly("ET.View");
            }

            CodeTypes codeTypes = World.Instance.AddSingleton<CodeTypes, Assembly[]>(new[]
            {
                typeof (World).Assembly, typeof (Init).Assembly, this.modelAssembly, this.viewAssembly
            });
            codeTypes.CodeProcess();

            Log.Info($"reload dll finish!");
        }
    }
}
