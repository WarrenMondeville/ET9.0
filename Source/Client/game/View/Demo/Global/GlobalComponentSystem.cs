using UnityEngine;

namespace ET.Client
{
    [FriendOf(typeof(GlobalComponent))]
    public class GlobalComponentAwakeSystem: AwakeSystem<GlobalComponent>
    {
        protected override void Awake(GlobalComponent self)
        {
            GlobalComponent.Instance = self;
            
            self.Global = GameObject.Find("/Global").transform;
            Transform unit = GameObject.Find("/Global/Unit")?.transform;
            self.Unit = unit ?? self.Global;
            Transform uiRoot = GameObject.Find("/Global/UI")?.transform;
            self.UI = uiRoot ?? self.Global.Find("UI");
            self.NormalRoot = self.UI.Find("Mid") ?? self.UI;
            self.PopUpRoot = self.UI.Find("High") ?? self.UI;
            self.FixedRoot = self.UI.Find("Low") ?? self.UI;
            self.OtherRoot = self.UI;
            self.PoolRoot = self.Global;
            self.GlobalConfig = Resources.Load<GlobalConfig>("GlobalConfig");
        }
    }
}
