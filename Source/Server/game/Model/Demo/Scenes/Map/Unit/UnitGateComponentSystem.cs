namespace ET.Server
{
    public static class UnitGateComponentSystem
    {
        [FriendOf(typeof(UnitGateComponent))]
        public class UnitGateComponentAwakeSystem : AwakeSystem<UnitGateComponent, long>
        {
            protected override void Awake(UnitGateComponent self, long a)
            {
                self.GateSessionActorId = a;
            }
        }
    }
}