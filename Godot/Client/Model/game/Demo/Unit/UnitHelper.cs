namespace Lemon.Client
{
    public static class UnitHelper
    {
        public static Unit GetMyUnitFromClientScene(Scene clientScene)
        {
            PlayerNode playerNode = clientScene.GetNode<PlayerNode>();
            Scene currentScene = clientScene.GetNode<CurrentScenesNode>().Scene;
            return currentScene.GetNode<UnitNode>().Get(playerNode.MyId);
        }
        
        public static Unit GetMyUnitFromCurrentScene(Scene currentScene)
        {
            PlayerNode playerNode = currentScene.Root().GetNode<PlayerNode>();
            return currentScene.GetNode<UnitNode>().Get(playerNode.MyId);
        }
        
        public static NumericNode GetMyUnitNumericNode(Scene currentScene)
        {
            Unit unit = UnitHelper.GetMyUnitFromCurrentScene(currentScene);
            return unit.GetNode<NumericNode>();
        }

    }
}