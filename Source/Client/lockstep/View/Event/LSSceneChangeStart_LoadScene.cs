using System;
using UnityEngine.SceneManagement;

namespace ET.Client
{
    /// <summary>
    /// 进入帧同步房间时加载 3D 场景（复用 Assets/Res/Scenes/Map1.unity）。
    /// </summary>
    [Event(SceneType.StateSync)]
    public class LSSceneChangeStart_LoadScene: AEvent<Scene, LSSceneChangeStart>
    {
        protected override async ETTask Run(Scene root, LSSceneChangeStart args)
        {
            try
            {
                Room room = args.Room;
                if (room == null)
                {
                    return;
                }

                ResourcesLoaderComponent resourcesLoaderComponent = root.GetComponent<ResourcesLoaderComponent>();
                await resourcesLoaderComponent.LoadSceneAsync($"Assets/Res/Scenes/{room.Name}.unity", LoadSceneMode.Single);
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }
}
