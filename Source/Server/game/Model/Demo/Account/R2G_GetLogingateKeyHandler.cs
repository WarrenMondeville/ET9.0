using System;

namespace ET.Server
{
    [MessageHandler(SceneType.Gate)]
    public class R2G_GetLogingateKeyHandler: MessageHandler<Scene, R2G_GetLoginGateKey, G2R_GetLoginGateKey>
    {
        protected override async ETTask Run(Scene scene, R2G_GetLoginGateKey request, G2R_GetLoginGateKey response)
        {
            if (scene.SceneType != SceneType.Gate)
            {
                Log.Error($"request scene error: {scene.SceneType}");
                response.Error = ErrorCode.Err_RequestSceneTypeError;
                return;
            }

            string key = TimeInfo.Instance.ServerNow().ToString() + RandomGenerator.RandInt64().ToString();
            scene.GetComponent<GateSessionKeyComponent>().Remove(request.AccountId);
            scene.GetComponent<GateSessionKeyComponent>().Add(request.AccountId, key);
            response.GateSessionKey = key.ToString();
            await ETTask.CompletedTask;
        }
    }
}
