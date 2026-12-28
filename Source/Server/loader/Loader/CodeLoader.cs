#if DOTNET
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace Lemon
{
    public class CodeLoader: Singleton<CodeLoader>, ISingletonAwake
    {
        private AssemblyLoadContext assemblyLoadContext;

        private Assembly assembly;

        private Assembly robotAssembly;

        public void Awake()
        {
        }

        public void Start()
        {
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (Assembly ass in assemblies)
            {
                if (ass.GetName().Name == "Lemon.Model")
                {
                    this.assembly = ass;
                    break;
                }
            }

            this.LoadRobotAssembly();

            List<Assembly> codeAssemblies = new() { typeof (World).Assembly, typeof (Init).Assembly, this.assembly };
            if (this.robotAssembly != null)
            {
                codeAssemblies.Add(this.robotAssembly);
            }
            World.Instance.AddSingleton<CodeTypes, Assembly[]>(codeAssemblies.ToArray());

            IStaticMethod start = new StaticMethod(this.assembly, "Lemon.Entry", "Start");
            start.Run();
        }

        private void LoadRobotAssembly()
        {
            assemblyLoadContext?.Unload();
            GC.Collect();
            assemblyLoadContext = new AssemblyLoadContext("Lemon.Robot", true);
            const string robotDll = "./Bin/Lemon.Robot.dll";
            if (File.Exists(robotDll))
            {
                this.robotAssembly = LoadAssembly(assemblyLoadContext, robotDll, "./Bin/Lemon.Robot.pdb");
                Log.Info("Lemon.Robot loaded, robot module enabled");
            }
            else
            {
                this.robotAssembly = null;
                Log.Warning("Lemon.Robot.dll not found, robot module disabled");
            }
        }

        private static Assembly LoadAssembly(AssemblyLoadContext context, string dllPath, string pdbPath)
        {
            byte[] dllBytes = File.ReadAllBytes(dllPath);
            if (!File.Exists(pdbPath))
            {
                return context.LoadFromStream(new MemoryStream(dllBytes));
            }
            byte[] pdbBytes = File.ReadAllBytes(pdbPath);
            return context.LoadFromStream(new MemoryStream(dllBytes), new MemoryStream(pdbBytes));
        }
        
        public void Reload()
        {
            this.LoadRobotAssembly();
			
            List<Assembly> codeAssemblies = new() { typeof (World).Assembly, typeof (Init).Assembly, this.assembly };
            if (this.robotAssembly != null)
            {
                codeAssemblies.Add(this.robotAssembly);
            }
            CodeTypes codeTypes = World.Instance.AddSingleton<CodeTypes, Assembly[]>(codeAssemblies.ToArray());

            codeTypes.CodeProcess();
            Log.Debug($"reload dll finish!");
        }
    }
}
#endif
