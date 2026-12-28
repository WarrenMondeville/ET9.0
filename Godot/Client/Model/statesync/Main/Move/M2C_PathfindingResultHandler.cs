using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
	[MessageHandler(SceneType.StateSync)]
	public class M2C_PathfindingResultHandler : MessageHandler<Scene, M2C_PathfindingResult>
	{
		protected override async UniTask Run(Scene root, M2C_PathfindingResult message)
		{
			Unit unit = CurrentScenesNode.CurrentScene(root)?.GetNode<UnitNode>()?.Get(message.Id);
			if (unit == null)
			{
				return;
			}

			MoveNode moveNode = unit.GetNode<MoveNode>();
			if (moveNode == null)
			{
				return;
			}

			float speed = unit.GetNode<NumericNode>().GetAsFloat(NumericType.Speed);

			await moveNode.MoveToAsync(message.Points, speed);
		}
	}
}
