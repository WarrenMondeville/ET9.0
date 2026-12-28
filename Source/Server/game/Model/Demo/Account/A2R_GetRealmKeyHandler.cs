using Cysharp.Threading.Tasks;
using System;

namespace Lemon.Server
{
    [MessageHandler(SceneType.Realm)]
    public class A2R_GetRealmKeyHandler: MessageHandler<Scene, A2R_GetRealmKey, R2A_GetRealmKey>
    {
        protected override async UniTask Run(Scene scene, A2R_GetRealmKey request, R2A_GetRealmKey response)
        {
            if (scene.SceneType != SceneType.Realm)
            {
                Log.Error($"request scene error: {scene.SceneType}");
                response.Error = ErrorCode.Err_RequestSceneTypeError;
                return;
            }

            string key = TimeInfo.Instance.ServerNow().ToString() + RandomGenerator.RandInt64().ToString();
            TokenNode tokenNode = scene.GetNode<TokenNode>();
            if (tokenNode == null)
            {
                tokenNode = scene.AddNode<TokenNode>();
            }
            tokenNode.Remove(request.AccountId);
            tokenNode.Add(request.AccountId, key);
            response.RealmKey = key.ToString();
            await UniTask.CompletedTask;
        }
    }
}
