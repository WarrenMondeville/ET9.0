using System;


namespace ET.Client
{
    public static partial class EnterMapHelper
    {
        public static async ETTask EnterMapAsync(Scene root)
        {
            try
            {
                ObjectWait objectWait = root.GetComponent<ObjectWait>();
                // 先登记等待，避免场景切换完成通知早于 EnterMap 响应到达造成丢唤醒。
                ETTask<Wait_SceneChangeFinish> sceneChangeFinishTask = objectWait.Wait<Wait_SceneChangeFinish>();
                G2C_EnterMap g2CEnterMap = await root.GetComponent<ClientSenderComponent>().Call(C2G_EnterMap.Create()) as G2C_EnterMap;
                if (g2CEnterMap == null || g2CEnterMap.Error != ErrorCode.ERR_Success)
                {
                    objectWait.Notify(new Wait_SceneChangeFinish() { Error = WaitTypeError.Cancel });
                    return;
                }
                // 等待场景切换完成
                await sceneChangeFinishTask;
                EventSystem.Instance.Publish(root, new EnterMapFinish());
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
            await ETTask.CompletedTask;
        }
    }
}