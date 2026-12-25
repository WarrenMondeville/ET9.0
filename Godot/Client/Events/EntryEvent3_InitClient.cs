using System;
using ET.GodotClient;

namespace ET.Client
{
    [Event(SceneType.StateSync)]
    public class EntryEvent3_InitClient : AEvent<Scene, EntryEvent3>
    {
        protected override async ETTask Run(Scene root, EntryEvent3 args)
        {
            root.AddComponent<GlobalComponent>();
            root.AddComponent<PlayerComponent>();
            root.AddComponent<CurrentScenesComponent>();
            root.AddComponent<AccountInfoComponent>();
            root.AddComponent<ServerInfosComponent>();
            root.AddComponent<RoleInfosComponent>();
            root.AddComponent<AdventureComponent>();
            root.AddComponent<BagComponent>();
            root.AddComponent<ChatComponent>();
            root.AddComponent<EquipmentsComponent>();
            root.AddComponent<ForgeComponent>();
            root.AddComponent<RankComponent>();
            root.AddComponent<TaskComponent>();

            EventSystem.Instance.Publish(root, new ET.EventType.AfterCreateClientScene() { ClientScene = root });
            await EventSystem.Instance.PublishAsync(root, new ET.EventType.AppStartInitFinish() { ClientScene = root });

            if (GodotBootConfig.Smoke == "ui")
            {
                await GodotUiSmokeRunner.RunAsync(root);
            }
            else if (!string.IsNullOrEmpty(GodotBootConfig.Smoke))
            {
                await GodotSmokeRunner.RunAsync(root);
            }
        }
    }
}
