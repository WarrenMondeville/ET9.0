using System;

namespace ET.Server
{
    [MessageHandler(SceneType.Map)]
    public class G2M_RequestEnterGameStateHandler:MessageLocationHandler<Unit,G2M_RequestEnterGameState,M2G_RequestEnterGameState>
    {
        protected override async ETTask Run(Unit unit, G2M_RequestEnterGameState request, M2G_RequestEnterGameState response)
        {
            //走到这里说明unit对象呗找到了,直接返回
            await ETTask.CompletedTask;
        }
    }
}