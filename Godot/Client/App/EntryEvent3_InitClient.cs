using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Client
{
    [Event(SceneType.StateSync)]
    public class EntryEvent3_InitClient : AEvent<Scene, EntryEvent3>
    {
        protected override async UniTask Run(Scene root, EntryEvent3 args)
        {
            root.AddNode<GlobalNode>();
            root.AddNode<PlayerNode>();
            root.AddNode<CurrentScenesNode>();
            root.AddNode<AccountInfoNode>();
            root.AddNode<ServerInfosNode>();
            root.AddNode<RoleInfosNode>();
            root.AddNode<AdventureNode>();
            root.AddNode<BagNode>();
            root.AddNode<ChatNode>();
            root.AddNode<EquipmentsNode>();
            root.AddNode<ForgeNode>();
            root.AddNode<RankNode>();
            root.AddNode<TaskNode>();

            EventSystem.Instance.Publish(root, new Lemon.EventType.AfterCreateClientScene() { ClientScene = root });
            await EventSystem.Instance.PublishAsync(root, new Lemon.EventType.AppStartInitFinish() { ClientScene = root });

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
