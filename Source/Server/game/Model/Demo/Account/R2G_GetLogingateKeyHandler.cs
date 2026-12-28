using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageHandler(SceneType.Gate)]
    public class R2G_GetLogingateKeyHandler: MessageHandler<Scene, R2G_GetLoginGateKey, G2R_GetLoginGateKey>
    {
        protected override async UniTask Run(Scene scene, R2G_GetLoginGateKey request, G2R_GetLoginGateKey response)
        {
            if (scene.SceneType != SceneType.Gate)
            {
                Log.Error($"request scene error: {scene.SceneType}");
                response.Error = ErrorCode.Err_RequestSceneTypeError;
                return;
            }

            string key = TimeInfo.Instance.ServerNow().ToString() + RandomGenerator.RandInt64().ToString();
            scene.GetNode<GateSessionKeyNode>().Remove(request.AccountId);
            scene.GetNode<GateSessionKeyNode>().Add(request.AccountId, key);
            response.GateSessionKey = key.ToString();
            await UniTask.CompletedTask;
        }
    }
}
