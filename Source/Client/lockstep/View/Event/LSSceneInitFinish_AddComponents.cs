namespace ET.Client
{
    /// <summary>
    /// 房间场景加载完成：创建单位视图、摄像机与操作组件。
    /// </summary>
    [Event(SceneType.StateSync)]
    public class LSSceneInitFinish_AddComponents: AEvent<Scene, LSSceneInitFinish>
    {
        protected override async ETTask Run(Scene root, LSSceneInitFinish args)
        {
            Room room = root.GetComponent<Room>();
            if (room == null)
            {
                return;
            }

            await room.AddComponent<LSUnitViewComponent>().InitAsync();

            room.AddComponent<LSCameraComponent>();

            if (!room.IsReplay)
            {
                room.AddComponent<LSOperaComponent>();
            }

            await ETTask.CompletedTask;
        }
    }
}
