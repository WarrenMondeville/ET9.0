using Cysharp.Threading.Tasks;
using System;


namespace Lemon.Server
{
	[MessageHandler(SceneType.Gate)]
	public class R2G_GetLoginKeyHandler : MessageHandler<Scene, R2G_GetLoginKey, G2R_GetLoginKey>
	{
		protected override async UniTask Run(Scene scene, R2G_GetLoginKey request, G2R_GetLoginKey response)
		{
			long key = RandomGenerator.RandInt64();
			scene.GetNode<GateSessionKeyNode>().Add(key, request.Account);
			response.Key = key;
			response.GateId = scene.Id;
			await UniTask.CompletedTask;
		}
	}
}