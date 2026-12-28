using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
	[MessageHandler(SceneType.StateSync)]
	public class M2C_RemoveUnitsHandler: MessageHandler<Scene, M2C_RemoveUnits>
	{
		protected override async UniTask Run(Scene root, M2C_RemoveUnits message)
		{	
			UnitNode unitNode = CurrentScenesNode.CurrentScene(root)?.GetNode<UnitNode>();
			if (unitNode == null)
			{
				return;
			}
			foreach (long unitId in message.Units)
			{
				unitNode.Remove(unitId);
			}

			await UniTask.CompletedTask;
		}
	}
}
