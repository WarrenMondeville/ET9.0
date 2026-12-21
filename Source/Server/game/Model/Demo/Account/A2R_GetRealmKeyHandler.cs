using System;

namespace ET.Server
{
    [MessageHandler(SceneType.Realm)]
    public class A2R_GetRealmKeyHandler: MessageHandler<Scene, A2R_GetRealmKey, R2A_GetRealmKey>
    {
        protected override async ETTask Run(Scene scene, A2R_GetRealmKey request, R2A_GetRealmKey response)
        {
            if (scene.SceneType != SceneType.Realm)
            {
                Log.Error($"request scene error: {scene.SceneType}");
                response.Error = ErrorCode.Err_RequestSceneTypeError;
                return;
            }

            string key = TimeInfo.Instance.ServerNow().ToString() + RandomGenerator.RandInt64().ToString();
            TokenComponent tokenComponent = scene.GetComponent<TokenComponent>();
            if (tokenComponent == null)
            {
                tokenComponent = scene.AddComponent<TokenComponent>();
            }
            tokenComponent.Remove(request.AccountId);
            tokenComponent.Add(request.AccountId, key);
            response.RealmKey = key.ToString();
            await ETTask.CompletedTask;
        }
    }
}
