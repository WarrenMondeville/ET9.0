using UnityEngine;

namespace ET.Client
{
    /// <summary>
    /// 房间内所有单位的视图管理，房间初始化完成后统一创建。
    /// </summary>
    public partial class LSUnitViewComponent: Entity, IAwake, IDestroy
    {
        public EntityRef<LSUnitView> myUnitView;

        public void Awake()
        {
        }

        public void Destroy()
        {
        }

        public async ETTask InitAsync()
        {
            Room room = this.GetParent<Room>();
            EntityRef<Room> roomRef = room;
            LSUnitComponent lsUnitComponent = room.LSWorld.GetComponent<LSUnitComponent>();
            Scene root = this.Root();

            GameObject prefab = null;
            foreach (long playerId in room.PlayerIds)
            {
                LSUnit lsUnit = lsUnitComponent.GetChild<LSUnit>(playerId);
                if (lsUnit == null)
                {
                    continue;
                }

                if (prefab == null)
                {
                    string assetsName = "Assets/Res/Unit/Unit.prefab";
                    GameObject bundleGameObject = await root.GetComponent<ResourcesLoaderComponent>().LoadAssetAsync<GameObject>(assetsName);
                    prefab = bundleGameObject.Get<GameObject>("Skeleton");
                }

                room = roomRef;
                GlobalComponent globalComponent = root.GetComponent<GlobalComponent>();
                GameObject unitGo = UnityEngine.Object.Instantiate(prefab, globalComponent.Unit, true);
                unitGo.transform.position = lsUnit.Position.ToVector();

                LSUnitView lsUnitView = this.AddChildWithId<LSUnitView, GameObject>(lsUnit.Id, unitGo);
                lsUnitView.AddComponent<LSAnimatorComponent>();
            }
        }
    }
}
