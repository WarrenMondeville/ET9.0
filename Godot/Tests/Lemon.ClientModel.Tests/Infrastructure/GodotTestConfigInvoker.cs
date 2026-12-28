using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.IO;

namespace Lemon.ClientTests
{
    [Invoke]
    public class GodotTestGetAllConfigBytes : AInvokeHandler<ConfigLoader.GetAllConfigBytes, UniTask<Dictionary<System.Type, byte[]>>>
    {
        public override async UniTask<Dictionary<System.Type, byte[]>> Handle(ConfigLoader.GetAllConfigBytes args)
        {
            Dictionary<System.Type, byte[]> output = new Dictionary<System.Type, byte[]>();
            HashSet<System.Type> configTypes = CodeTypes.Instance.GetTypes(typeof (ConfigAttribute));
            foreach (System.Type configType in configTypes)
            {
                output[configType] = File.ReadAllBytes(ConfigPath(configType.Name));
            }
            await UniTask.CompletedTask;
            return output;
        }

        public static string ConfigPath(string configName)
        {
            return Path.Combine(System.AppContext.BaseDirectory, "TestData", "Bytes", "c", configName + ".bytes");
        }
    }

    [Invoke]
    public class GodotTestGetOneConfigBytes : AInvokeHandler<ConfigLoader.GetOneConfigBytes, UniTask<byte[]>>
    {
        public override async UniTask<byte[]> Handle(ConfigLoader.GetOneConfigBytes args)
        {
            await UniTask.CompletedTask;
            return File.ReadAllBytes(GodotTestGetAllConfigBytes.ConfigPath(args.ConfigName));
        }
    }
}
