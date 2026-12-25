using System;
using System.Collections.Generic;
using ET.GodotClient;

namespace ET
{
    [Invoke]
    public class GetAllConfigBytes_Godot: AInvokeHandler<ConfigLoader.GetAllConfigBytes, ETTask<Dictionary<Type, byte[]>>>
    {
        public override async ETTask<Dictionary<Type, byte[]>> Handle(ConfigLoader.GetAllConfigBytes args)
        {
            Dictionary<Type, byte[]> output = new Dictionary<Type, byte[]>();
            HashSet<Type> configTypes = CodeTypes.Instance.GetTypes(typeof(ConfigAttribute));
            List<string> startConfigs = new List<string>()
            {
                "StartMachineConfigCategory",
                "StartProcessConfigCategory",
                "StartSceneConfigCategory",
                "StartZoneConfigCategory",
            };

            foreach (Type configType in configTypes)
            {
                string configFilePath;
                if (startConfigs.Contains(configType.Name))
                {
                    configFilePath = $"res://Assets/Config/Bytes/{GodotBootConfig.ConfigMode}/{Options.Instance.StartConfig}/{configType.Name}.bytes";
                }
                else
                {
                    configFilePath = GodotFiles.ConfigBytesPath(configType.Name);
                }
                output[configType] = GodotFiles.ReadBytes(configFilePath);
            }

            await ETTask.CompletedTask;
            return output;
        }
    }

    [Invoke]
    public class GetOneConfigBytes_Godot: AInvokeHandler<ConfigLoader.GetOneConfigBytes, ETTask<byte[]>>
    {
        public override async ETTask<byte[]> Handle(ConfigLoader.GetOneConfigBytes args)
        {
            List<string> startConfigs = new List<string>()
            {
                "StartMachineConfigCategory",
                "StartProcessConfigCategory",
                "StartSceneConfigCategory",
                "StartZoneConfigCategory",
            };

            string configName = args.ConfigName;
            string configFilePath;
            if (startConfigs.Contains(configName))
            {
                configFilePath = $"res://Assets/Config/Bytes/{GodotBootConfig.ConfigMode}/{Options.Instance.StartConfig}/{configName}.bytes";
            }
            else
            {
                configFilePath = GodotFiles.ConfigBytesPath(configName);
            }

            await ETTask.CompletedTask;
            return GodotFiles.ReadBytes(configFilePath);
        }
    }
}
