namespace Lemon
{
    public static class LSUnitFactory
    {
        public static LSUnit Init(LSWorld lsWorld, LockStepUnitInfo unitInfo)
        {
            LSUnitNode lsUnitNode = lsWorld.GetNode<LSUnitNode>();
            LSUnit lsUnit = lsUnitNode.AddChildWithId<LSUnit>(unitInfo.PlayerId);

            lsUnit.Position = unitInfo.Position;
            lsUnit.Rotation = unitInfo.Rotation;

            lsUnit.AddNode<LSInputNode>();
            return lsUnit;
        }
    }
}
