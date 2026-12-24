namespace ET.Client
{
    /// <summary>
    /// 客户端启动完成时挂上帧同步调试入口（按 M 匹配）。
    /// </summary>
    [Event(SceneType.StateSync)]
    public class AppStartInitFinish_AddLSDebugMatch: AEvent<Scene, EventType.AppStartInitFinish>
    {
        protected override async ETTask Run(Scene root, EventType.AppStartInitFinish args)
        {
            if (root.GetComponent<LSDebugMatchComponent>() == null)
            {
                root.AddComponent<LSDebugMatchComponent>();
            }

            await ETTask.CompletedTask;
        }
    }
}
