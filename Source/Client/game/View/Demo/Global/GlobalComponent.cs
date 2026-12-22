using System.Collections.Generic;
using UnityEngine;
using YooAsset;

namespace ET.Client
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class GlobalComponent: Entity, IAwake
    {
        [StaticField]
        public static GlobalComponent Instance;
        
        public Transform Global;
        public Transform Unit { get; set; }
        public Transform UI;
        
        public Transform NormalRoot{ get; set; }
        public Transform PopUpRoot{ get; set; }
        public Transform FixedRoot{ get; set; }
        public Transform PoolRoot{ get; set; }
        public Transform OtherRoot{ get; set; }

        public GlobalConfig GlobalConfig { get; set; }

        public readonly Dictionary<string, HandleBase> AssetHandles = new Dictionary<string, HandleBase>();

        private void Awake()
        {
            GlobalComponent.Instance = this;

            this.Global = GameObject.Find("/Global").transform;
            Transform unit = GameObject.Find("/Global/Unit")?.transform;
            this.Unit = unit ?? this.Global;
            Transform uiRoot = GameObject.Find("/Global/UI")?.transform;
            this.UI = uiRoot ?? this.Global.Find("UI");
            this.NormalRoot = this.UI.Find("Mid") ?? this.UI;
            this.PopUpRoot = this.UI.Find("High") ?? this.UI;
            this.FixedRoot = this.UI.Find("Low") ?? this.UI;
            this.OtherRoot = this.UI;
            this.PoolRoot = this.Global;
            this.GlobalConfig = Resources.Load<GlobalConfig>("GlobalConfig");
        }

        public class GlobalComponent_AwakeSystem: AwakeSystem<GlobalComponent>
        {
            protected override void Awake(GlobalComponent self)
            {
                self.Awake();
            }
        }
    }
}
