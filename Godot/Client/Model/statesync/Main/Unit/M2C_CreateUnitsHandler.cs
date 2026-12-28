using Cysharp.Threading.Tasks;
namespace Lemon.Client
{
	[MessageHandler(SceneType.StateSync)]
	public class M2C_CreateUnitsHandler: MessageHandler<Scene, M2C_CreateUnits>
	{
		protected override async UniTask Run(Scene root, M2C_CreateUnits message)
		{
			Scene currentScene = CurrentScenesNode.CurrentScene(root);
			UnitNode unitNode = currentScene?.GetNode<UnitNode>();
			if (unitNode == null)
			{
				return;
			}
			
			foreach (UnitInfo unitInfo in message.Units)
			{
				if (unitNode.Get(unitInfo.UnitId) != null)
				{
					continue;
				}
				Unit unit = UnitFactory.Create(currentScene, unitInfo);
			}
			await UniTask.CompletedTask;
		}
	}
}
