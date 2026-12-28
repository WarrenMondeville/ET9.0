using Cysharp.Threading.Tasks;
using Unity.Mathematics;

namespace Lemon.Client
{
	[MessageHandler(SceneType.StateSync)]
	public class M2C_StopHandler : MessageHandler<Scene, M2C_Stop>
	{
		protected override async UniTask Run(Scene root, M2C_Stop message)
		{
			Unit unit = CurrentScenesNode.CurrentScene(root)?.GetNode<UnitNode>()?.Get(message.Id);
			if (unit == null)
			{
				return;
			}

			MoveNode moveNode = unit.GetNode<MoveNode>();
			moveNode?.Stop(message.Error == 0);
			unit.Position = message.Position;
			unit.Rotation = message.Rotation;
			unit.GetNode<ObjectWait>()?.Notify(new Wait_UnitStop() {Error = message.Error});
			await UniTask.CompletedTask;
		}
	}
}
